using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class InventoryListForm : Form
    {
        public InventoryListForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            btnAcknowledgeLowStock.Visible = SessionContext.IsAdmin;
            btnAcknowledgeLowStock.Enabled = SessionContext.IsAdmin;
            LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var rows = db.Items
                        .OrderBy(i => i.ItemName)
                        .Select(i => new
                        {
                            i.ItemId,
                            i.ItemName,
                            i.UnitOfMeasure,
                            i.DefaultUnitCost,
                            i.CurrentStockQty,
                            i.RestockThreshold,
                            RestockStatus = i.CurrentStockQty <= i.RestockThreshold ? "LOW STOCK" : "OK"
                        })
                        .ToList();

                    dgvItems.DataSource = rows;
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Inventory Load Error");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAcknowledgeLowStock_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin)
            {
                MessageBox.Show("Only Admin can approve low-stock reorder requests.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Select an item first.", "Low-Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int itemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["ItemId"].Value);
            string itemName = Convert.ToString(dgvItems.CurrentRow.Cells["ItemName"].Value);
            int currentStock = Convert.ToInt32(dgvItems.CurrentRow.Cells["CurrentStockQty"].Value);
            int threshold = Convert.ToInt32(dgvItems.CurrentRow.Cells["RestockThreshold"].Value);

            if (currentStock > threshold)
            {
                MessageBox.Show("Selected item is above the reorder level.", "Low-Stock Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int reorderQty = Math.Max(1, (threshold * 2) - currentStock);
            string reqNum = DbHelper.GenerateReferenceNumber("REO");

            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var created = db.usp_CreateRequisition(
                        reqNum,
                        SessionContext.CurrentUserId,
                        "Low-Stock Reorder Hand-Off: " + itemName,
                        itemId,
                        "Standard",
                        reorderQty).FirstOrDefault();

                    if (created != null && created.CreatedRequisitionId.HasValue)
                    {
                        db.usp_ReviewRequisition(
                            created.CreatedRequisitionId.Value,
                            SessionContext.CurrentUserId,
                            true);
                    }
                }

                MessageBox.Show(
                    string.Format("Low-stock alert reviewed and reorder request {0} (Qty: {1}) approved.", reqNum, reorderQty),
                    "Reorder Approved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadInventory();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Low-Stock Hand-Off Error");
            }
        }
    }
}