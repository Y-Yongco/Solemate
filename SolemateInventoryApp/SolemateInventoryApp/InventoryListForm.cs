using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class InventoryListForm : Form
    {
        private sealed class InventoryRow
        {
            public int ItemId { get; set; }
            public string ItemName { get; set; }
            public string UnitOfMeasure { get; set; }
            public decimal DefaultUnitCost { get; set; }
            public int CurrentStockQty { get; set; }
            public int RestockThreshold { get; set; }
            public string RestockStatus { get; set; }
        }

        private List<InventoryRow> _allRows = new List<InventoryRow>();
        private readonly Timer _searchTimer = new Timer { Interval = 250 };

        public InventoryListForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            _searchTimer.Tick += SearchTimer_Tick;
            btnAcknowledgeLowStock.Visible = SessionContext.IsAdmin;
            btnAcknowledgeLowStock.Enabled = SessionContext.IsAdmin;
            LoadInventory();
        }

        private void SetLoading(bool isLoading)
        {
            UseWaitCursor = isLoading;
            btnRefresh.Enabled = !isLoading;
            btnBack.Enabled = !isLoading;
            txtSearch.Enabled = !isLoading;
            btnClearSearch.Enabled = !isLoading;
            if (SessionContext.IsAdmin)
            {
                btnAcknowledgeLowStock.Enabled = !isLoading;
            }
        }

        private void LoadInventory()
        {
            SetLoading(true);
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    _allRows = db.Items
                        .OrderBy(i => i.ItemName)
                        .Select(i => new InventoryRow
                        {
                            ItemId = i.ItemId,
                            ItemName = i.ItemName,
                            UnitOfMeasure = i.UnitOfMeasure,
                            DefaultUnitCost = i.DefaultUnitCost,
                            CurrentStockQty = i.CurrentStockQty,
                            RestockThreshold = i.RestockThreshold,
                            RestockStatus = i.CurrentStockQty <= i.RestockThreshold ? "LOW STOCK" : "OK"
                        })
                        .ToList();
                }

                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Inventory Load Error");
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void ApplySearchFilter()
        {
            string query = (txtSearch.Text ?? string.Empty).Trim();
            btnClearSearch.Visible = query.Length > 0;

            var filtered = string.IsNullOrEmpty(query)
                ? _allRows
                : _allRows.Where(r =>
                    (!string.IsNullOrEmpty(r.ItemName) && r.ItemName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(r.UnitOfMeasure) && r.UnitOfMeasure.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(r.RestockStatus) && r.RestockStatus.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
                    .ToList();

            dgvItems.DataSource = filtered;
            lblEmptyState.Text = string.IsNullOrEmpty(query)
                ? "No inventory items found."
                : string.Format("No inventory items match \"{0}\".", query);
            lblEmptyState.Visible = filtered.Count == 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            ApplySearchFilter();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            txtSearch.Clear();
            ApplySearchFilter();
            txtSearch.Focus();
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

                NotificationService.CreateNotification(
                    "Reorder Approved: " + itemName,
                    string.Format("Approved reorder {0} for {1} unit(s) by {2}.",
                        reqNum, reorderQty, SessionContext.CurrentUserName),
                    "ReorderApproved",
                    reqNum,
                    itemId,
                    SessionContext.CurrentUserId);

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