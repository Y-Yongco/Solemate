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
            LoadItems();
            txtRefNo.Text = DbHelper.GenerateReferenceNumber("ISS");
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
                            Display = i.ItemName + " (Available: " + i.CurrentStockQty + ", Reorder: " + i.RestockThreshold + ")"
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
                    string holdReqNum = DbHelper.GenerateReferenceNumber("SHT");
                    using (var db = DbHelper.CreateContext())
                    {
                        db.usp_CreateRequisition(
                            holdReqNum,
                            SessionContext.CurrentUserId,
                            string.Format("SHORTAGE HOLD ({0}): Requested {1} of '{2}', available {3}.",
                                refNo, qty, itemName, availableStock),
                            itemId,
                            "Issuance Hold",
                            qty);
                    }

                    NotificationService.CreateNotification(
                        "Shortage Hold: " + itemName,
                        string.Format("Requested {0} of '{1}', only {2} available (Ref {3}, Hold {4}).",
                            qty, itemName, availableStock, refNo, holdReqNum),
                        "ShortageHold",
                        holdReqNum,
                        itemId,
                        SessionContext.CurrentUserId);

                    MessageBox.Show(
                        string.Format(
                            "Insufficient stock for '{0}' (Available: {1}, Requested: {2}).\nShortage flagged and transaction held under Requisition {3} for Admin review (override or reject).",
                            itemName, availableStock, qty, holdReqNum),
                        "Shortage Flagged — On Hold",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    LoadItems();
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
                DbHelper.ShowDbError(ex, "Stock-Out Error");
            }
        }
    }
}