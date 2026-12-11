using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class StockOutForm : Form
    {
        public StockOutForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.ConfigureInventoryWindow(this, 780, 580, 680, 545);
            ThemeHelper.CenterCard(pnlCenterWrapper, pnlCard);
            cboItem.SelectedIndexChanged += delegate { UpdateFormGuidance(); };
            numQty.ValueChanged += delegate { UpdateFormGuidance(); };
            chkAuthConfirmed.CheckedChanged += delegate { UpdateFormGuidance(); };
            txtRefNo.ReadOnly = true;
            LoadItems();
            txtRefNo.Text = DbHelper.GenerateReferenceNumber("ISS");
            UpdateFormGuidance();
        }

        private void LoadItems()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var items = db.ExecuteQuery<Item>("SELECT ItemId,ItemName,UnitOfMeasure,DefaultUnitCost,RestockThreshold,CurrentStockQty FROM dbo.Items WHERE IsActive=1 ORDER BY ItemName")
                        .Select(i => new StockChoice
                        {
                            ItemId = i.ItemId,
                            CurrentStockQty = i.CurrentStockQty,
                            RestockThreshold = i.RestockThreshold,
                            Display = i.ItemName + " (Available: " + i.CurrentStockQty + ", Reorder: " + i.RestockThreshold + ")"
                        })
                        .ToList();

                    cboItem.DisplayMember = "Display";
                    cboItem.ValueMember = "ItemId";
                    cboItem.DataSource = items;
                    cboItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Items Error");
            }
        }

        private void UpdateFormGuidance()
        {
            var item = cboItem.SelectedItem as StockChoice;
            bool confirmed = chkAuthConfirmed.Checked;
            if (item == null)
                lblStockPreview.Text = "Select a product to see its last loaded stock balance.";
            else
            {
                lblStockPreview.Text = string.Format("Last loaded stock: {0:N0}  |  Reorder level: {1:N0}", item.CurrentStockQty, item.RestockThreshold);
                if (numQty.Value > item.CurrentStockQty)
                    lblStockPreview.Text += "\nIf shortage remains, saving will submit an RF instead of issuing stock.";
            }
            lblValidation.Text = item == null ? "Select a product to continue." : !confirmed ? "Confirm the checkbox before recording this transaction." : "";
            btnConfirmStockOut.Enabled = item != null && confirmed;
            btnConfirmStockOut.Text = item != null && numQty.Value > item.CurrentStockQty ? "Submit shortage RF" : "Record stock out";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirmStockOut_Click(object sender, EventArgs e)
        {
            if (!chkAuthConfirmed.Checked)
            {
                MessageBox.Show("Please confirm quantity and issuance authorization.", "Authorization Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboItem.SelectedValue == null)
            {
                MessageBox.Show("Please select an item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int itemId = Convert.ToInt32(cboItem.SelectedValue);
            int qty = (int)numQty.Value;
            string refNo = string.IsNullOrWhiteSpace(txtRefNo.Text)
                ? DbHelper.GenerateReferenceNumber("ISS")
                : txtRefNo.Text.Trim();

            try
            {
                int availableStock;
                int reorderLevel;
                string itemName;

                using (var db = DbHelper.CreateContext())
                {
                    var item = db.Items.First(i => i.ItemId == itemId);
                    availableStock = item.CurrentStockQty;
                    reorderLevel = item.RestockThreshold;
                    itemName = item.ItemName;
                }

                // Flowchart decision: [System - Auto] Sufficient available stock?
                if (availableStock < qty)
                {
                    int rfId;
                    using (var db = DbHelper.CreateContext())
                    {
                        // ItemId and qty are typed integers, not user-entered XML fragments.
                        string lines = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                            "<Lines><Line ItemId=\"{0}\" Quantity=\"{1}\"/></Lines>", itemId, qty);
                        using (var result = db.usp_RfSave(SessionContext.CurrentUserId, 0, 0, "Inventory issuance shortage: " + itemName, lines, true, "StockIssue"))
                            rfId = result.Single().Id.Value;
                    }
                    MessageBox.Show("Insufficient stock. RF2-" + rfId + " was submitted for approval. Available stock will be used first; Purchasing receives the remaining shortage.", "Stock issue RF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                int updatedStock = 0;
                bool restockTriggered = false;

                using (var db = DbHelper.CreateContext())
                {
                    var result = db.usp_ProcessInventoryTransaction(
                        "Releasing",
                        itemId,
                        qty,
                        refNo,
                        SessionContext.CurrentUserId).FirstOrDefault();

                    if (result != null)
                    {
                        updatedStock = result.UpdatedStockQty ?? 0;
                        restockTriggered = result.RestockAlertTriggered == true;
                    }
                }

                NotificationService.CreateNotification(
                    "Stock-Out Issued: " + itemName,
                    string.Format("Issued -{0} unit(s) under Ref {1} by {2}. Balance: {3}.",
                        qty, refNo, SessionContext.CurrentUserName, updatedStock),
                    "StockOut",
                    refNo,
                    itemId,
                    SessionContext.CurrentUserId);

                string msg = string.Format(
                    "Stock-Out Complete.\nReference No.: {0}\nUpdated Stock Balance: {1}",
                    refNo, updatedStock);

                if (restockTriggered)
                {
                    NotificationService.CreateNotification(
                        "Low-Stock Alert: " + itemName,
                        string.Format("'{0}' reached/dropped below reorder level ({1}). Current stock: {2}.",
                            itemName, reorderLevel, updatedStock),
                        "LowStock",
                        refNo,
                        itemId,
                        SessionContext.CurrentUserId);

                    msg += string.Format(
                        "\n\n[LOW-STOCK ALERT FOR ADMIN] '{0}' is at or below reorder level ({1}).",
                        itemName, reorderLevel);
                    MessageBox.Show(msg, "Low-Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(msg, "Updated Stock Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtRefNo.Text = DbHelper.GenerateReferenceNumber("ISS");
                chkAuthConfirmed.Checked = false;
                numQty.Value = 1;
                LoadItems();
            }
            catch (Exception ex)
            {
                lblValidation.Text = "Could not complete the operation. Review the error and check stock / history before retrying.";
                DbHelper.ShowDbError(ex, "Stock-Out Error");
            }
        }
    }
}