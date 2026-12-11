using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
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
            ThemeHelper.ConfigureInventoryWindow(this, 1120, 650, 850, 430);
            cboStatusFilter.Items.AddRange(new object[] { "All products", "Low / out of stock", "Out of stock", "Above reorder level" });
            cboStatusFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndexChanged += delegate { ApplySearchFilter(); };
            dgvItems.SelectionChanged += delegate { UpdateSelection(); };
            dgvItems.CellFormatting += FormatStockStatus;
            _searchTimer.Tick += SearchTimer_Tick;
            btnAcknowledgeLowStock.Visible = true;
            btnAcknowledgeLowStock.Text = "Create low-stock RF";
            btnAcknowledgeLowStock.Enabled = true;
            LoadInventory();
            Activated += delegate { LoadInventory(); };
            global::SolemateShared.WorkflowRefresh.Attach(this, LoadInventory, dgvItems);
        }

        private void SetLoading(bool isLoading)
        {
            UseWaitCursor = isLoading;
            btnRefresh.Enabled = !isLoading;
            btnBack.Enabled = !isLoading;
            txtSearch.Enabled = !isLoading;
            btnClearSearch.Enabled = !isLoading && (txtSearch.Text.Trim().Length > 0 || cboStatusFilter.SelectedIndex > 0);
            cboStatusFilter.Enabled = !isLoading;
            if (isLoading) btnAcknowledgeLowStock.Enabled = false; else UpdateSelection();
        }

        private void LoadInventory()
        {
            SetLoading(true);
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    _allRows = db.ExecuteQuery<Item>("SELECT ItemId,ItemName,UnitOfMeasure,DefaultUnitCost,RestockThreshold,CurrentStockQty FROM dbo.Items WHERE IsActive=1 ORDER BY ItemName")
                        .Select(i => new InventoryRow
                        {
                            ItemId = i.ItemId,
                            ItemName = i.ItemName,
                            UnitOfMeasure = i.UnitOfMeasure,
                            DefaultUnitCost = i.DefaultUnitCost,
                            CurrentStockQty = i.CurrentStockQty,
                            RestockThreshold = i.RestockThreshold,
                            RestockStatus = i.CurrentStockQty <= 0 ? "OUT OF STOCK" : i.CurrentStockQty <= i.RestockThreshold ? "LOW STOCK" : "IN STOCK"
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
            var rows = _allRows.Where(r => query.Length == 0 ||
                (r.ItemName ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (r.UnitOfMeasure ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.RestockStatus.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || r.ItemId.ToString() == query);
            if (cboStatusFilter.SelectedIndex == 1) rows = rows.Where(r => r.CurrentStockQty <= r.RestockThreshold);
            if (cboStatusFilter.SelectedIndex == 2) rows = rows.Where(r => r.CurrentStockQty <= 0);
            if (cboStatusFilter.SelectedIndex == 3) rows = rows.Where(r => r.CurrentStockQty > r.RestockThreshold && r.CurrentStockQty > 0);
            var filtered = rows.ToList();
            ThemeHelper.BindRows(dgvItems, filtered, "ItemId", "ItemName ASC");
            ThemeHelper.HideColumn(dgvItems, "ItemId");
            ThemeHelper.Column(dgvItems, "ItemName", "Product", 180);
            ThemeHelper.Column(dgvItems, "UnitOfMeasure", "Unit", 70);
            ThemeHelper.Column(dgvItems, "DefaultUnitCost", "Unit cost (PHP)", 90, "N2", true);
            ThemeHelper.Column(dgvItems, "CurrentStockQty", "On hand", 75, "N0", true);
            ThemeHelper.Column(dgvItems, "RestockThreshold", "Reorder level", 85, "N0", true);
            ThemeHelper.Column(dgvItems, "RestockStatus", "Stock status", 110);
            lblCount.Text = string.Format("Showing {0:N0} of {1:N0} products  |  {2:N0} at or below reorder level", filtered.Count, _allRows.Count, _allRows.Count(r => r.CurrentStockQty <= r.RestockThreshold));
            lblEmptyState.Text = "No matching products. Try clearing the filters.";
            lblEmptyState.Visible = filtered.Count == 0;
            if (lblEmptyState.Visible) lblEmptyState.BringToFront();
            btnClearSearch.Enabled = !UseWaitCursor && (query.Length > 0 || cboStatusFilter.SelectedIndex > 0);
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var row = dgvItems.CurrentRow;
            bool eligible = row != null && dgvItems.Columns.Contains("RestockThreshold") && dgvItems.Columns.Contains("CurrentStockQty") &&
                row.Cells["CurrentStockQty"].Value is int && row.Cells["RestockThreshold"].Value is int &&
                Convert.ToInt32(row.Cells["CurrentStockQty"].Value) <= Convert.ToInt32(row.Cells["RestockThreshold"].Value);
            btnAcknowledgeLowStock.Enabled = eligible && !UseWaitCursor;
        }

        private void FormatStockStatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name != "RestockStatus") return;
            string status = Convert.ToString(e.Value);
            e.CellStyle.ForeColor = status == "IN STOCK" ? Color.FromArgb(21, 100, 60) : status == "OUT OF STOCK" ? ThemeHelper.PrimaryRed : Color.FromArgb(145, 85, 10);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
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
            cboStatusFilter.SelectedIndex = 0;
            _searchTimer.Stop();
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

            try
            {
                if (MessageBox.Show("Submit a replenishment RF for " + itemName + "? The current shortage will be calculated in SQL.", "Create RF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                using (var db = DbHelper.CreateContext())
                {
                    int rfId;
                    using (var result = db.usp_RfCreateLowStock(SessionContext.CurrentUserId, itemId))
                        rfId = result.Single().Id.Value;
                    MessageBox.Show("RF2-" + rfId + " submitted. Review it in Requisitions. A different Admin must approve an Admin-created request.", "RF created");
                }
                LoadInventory();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Low-Stock Hand-Off Error");
            }
        }
    }
}