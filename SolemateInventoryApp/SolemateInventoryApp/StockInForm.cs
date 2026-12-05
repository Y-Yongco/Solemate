using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class StockInForm : Form
    {
        public StockInForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            LoadItems();
            txtRefNo.Text = DbHelper.GenerateReferenceNumber("RCV");
        }

        private void LoadItems()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var items = db.Items
                        .OrderBy(i => i.ItemName)
                        .Select(i => new
                        {
                            i.ItemId,
                            Display = i.ItemName + " (Stock: " + i.CurrentStockQty + ", Reorder: " + i.RestockThreshold + ")"
                        })
                        .ToList();

                    cboItem.DataSource = items;
                    cboItem.DisplayMember = "Display";
                    cboItem.ValueMember = "ItemId";
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Items Error");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirmStockIn_Click(object sender, EventArgs e)
        {
            if (!chkInspectConfirmed.Checked)
            {
                MessageBox.Show("Please confirm inspection and accepted quantity first.", "Inspection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboItem.SelectedValue == null)
            {
                MessageBox.Show("Please select an item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int itemId = Convert.ToInt32(cboItem.SelectedValue);
            int acceptedQty = (int)numAcceptedQty.Value;
            string refNo = string.IsNullOrWhiteSpace(txtRefNo.Text)
                ? DbHelper.GenerateReferenceNumber("RCV")
                : txtRefNo.Text.Trim();

            try
            {
                int updatedStock = 0;
                bool restockTriggered = false;
                string itemName = string.Empty;
                int reorderLevel = 0;

                using (var db = DbHelper.CreateContext())
                {
                    var item = db.Items.First(i => i.ItemId == itemId);
                    itemName = item.ItemName;
                    reorderLevel = item.RestockThreshold;

                    var result = db.usp_ProcessInventoryTransaction(
                        "Receiving",
                        itemId,
                        acceptedQty,
                        refNo,
                        SessionContext.CurrentUserId).FirstOrDefault();

                    if (result != null)
                    {
                        updatedStock = result.UpdatedStockQty ?? 0;
                        restockTriggered = result.RestockAlertTriggered == true;
                    }
                }

                NotificationService.CreateNotification(
                    "Stock-In Recorded: " + itemName,
                    string.Format("Received +{0} unit(s) under Ref {1} by {2}. Balance: {3}.",
                        acceptedQty, refNo, SessionContext.CurrentUserName, updatedStock),
                    "StockIn",
                    refNo,
                    itemId,
                    SessionContext.CurrentUserId);

                string msg = string.Format(
                    "Stock-In Complete.\nReference No.: {0}\nUpdated Stock Balance: {1}",
                    refNo, updatedStock);

                if (restockTriggered)
                {
                    NotificationService.CreateNotification(
                        "Low-Stock Alert: " + itemName,
                        string.Format("'{0}' is at or below reorder threshold ({1}). Current stock: {2}.",
                            itemName, reorderLevel, updatedStock),
                        "LowStock",
                        refNo,
                        itemId,
                        SessionContext.CurrentUserId);

                    msg += string.Format(
                        "\n\n[LOW-STOCK ALERT FOR ADMIN] '{0}' is at or below reorder level ({1}).",
                        itemName, reorderLevel);

                    MessageBox.Show(msg, "Low-Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (SessionContext.IsAdmin)
                    {
                        var ans = MessageBox.Show(
                            "As Admin, approve a reorder request for this item now?",
                            "Admin Reorder Approval",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (ans == DialogResult.Yes)
                        {
                            using (var db = DbHelper.CreateContext())
                            {
                                int reqQty = Math.Max(1, (reorderLevel * 2) - updatedStock);
                                string reqNum = DbHelper.GenerateReferenceNumber("REO");
                                var created = db.usp_CreateRequisition(
                                    reqNum,
                                    SessionContext.CurrentUserId,
                                    "Stock-In Low-Stock Reorder: " + itemName,
                                    itemId,
                                    "Standard",
                                    reqQty).FirstOrDefault();

                                if (created != null && created.CreatedRequisitionId.HasValue)
                                {
                                    db.usp_ReviewRequisition(created.CreatedRequisitionId.Value, SessionContext.CurrentUserId, true);
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(msg, "Updated Stock Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtRefNo.Text = DbHelper.GenerateReferenceNumber("RCV");
                chkInspectConfirmed.Checked = false;
                numAcceptedQty.Value = 1;
                LoadItems();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Stock-In Error");
            }
        }
    }
}