using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmInventory : Form
    {
        private readonly SessionUser currentUser;

        private List<Item> inventoryItems =
            new List<Item>();

        private bool loadingInventory;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmInventory()
        {
            InitializeComponent();
        }

        public FrmInventory(SessionUser user)
            : this()
        {
            if (user == null ||
                (user.Role != "Admin" &&
                 user.Role != "Staff"))
            {
                throw new UnauthorizedAccessException(
                    "Inventory access is not authorized.");
            }

            currentUser = user;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmInventory_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            lblTitle.Text =
                currentUser.IsAdmin
                ? "Inventory Management"
                : "Inventory Availability";

            lblSubtitle.Text =
                currentUser.IsAdmin
                ? "Monitor inventory and stock movements."
                : "View available inventory items.";

            btnHistory.Visible =
                currentUser.IsAdmin;

            loadingInventory = true;

            cmbStatus.Items.Clear();

            cmbStatus.Items.AddRange(
                new object[]
                {
                    "All Items",
                    "Available",
                    "Low Stock",
                    "Out of Stock"
                });

            cmbStatus.SelectedIndex = 0;

            loadingInventory = false;

            LoadInventory();
        }

        // ==========================================
        // ERROR HANDLING
        // ==========================================

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Inventory Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // DETERMINE STOCK STATUS
        // ==========================================

        private string GetStockStatus(Item item)
        {
            if (item.CurrentStockQty <= 0)
                return "Out of Stock";

            if (item.CurrentStockQty <=
                item.RestockThreshold)
            {
                return "Low Stock";
            }

            return "Available";
        }

        // ==========================================
        // LOAD INVENTORY FROM SQL SERVER
        // ==========================================

        private void LoadInventory()
        {
            Execute(() =>
            {
                loadingInventory = true;

                Cursor = Cursors.WaitCursor;

                try
                {
                    inventoryItems =
                        Database.GetInventory();

                    UpdateStatistics();

                    lblLastUpdated.Text =
                        "Last updated: " +
                        DateTime.Now.ToString(
                            "MMM dd, yyyy hh:mm:ss tt");
                }
                finally
                {
                    loadingInventory = false;

                    Cursor = Cursors.Default;
                }

                ApplyFilters();
            });
        }

        // ==========================================
        // INVENTORY SUMMARY STATISTICS
        // ==========================================

        private void UpdateStatistics()
        {
            lblTotalValue.Text =
                inventoryItems.Count.ToString();

            lblAvailableValue.Text =
                inventoryItems.Count(item =>
                    GetStockStatus(item)
                    == "Available").ToString();

            lblLowStockValue.Text =
                inventoryItems.Count(item =>
                    GetStockStatus(item)
                    == "Low Stock").ToString();

            lblOutOfStockValue.Text =
                inventoryItems.Count(item =>
                    GetStockStatus(item)
                    == "Out of Stock").ToString();
        }

        // ==========================================
        // SEARCH AND FILTER INVENTORY
        // ==========================================

        private void ApplyFilters()
        {
            if (loadingInventory)
                return;

            string search =
                txtSearch.Text.Trim();

            string status =
                Convert.ToString(
                    cmbStatus.SelectedItem);

            IEnumerable<Item> filtered =
                inventoryItems;

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(item =>
                    item.ItemName.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0);
            }

            if (!string.IsNullOrWhiteSpace(status) &&
                status != "All Items")
            {
                filtered = filtered.Where(item =>
                    GetStockStatus(item) == status);
            }

            var records = filtered
                .OrderBy(item => item.ItemName)
                .Select(item => new
                {
                    ID = item.ItemId,

                    Item = item.ItemName,

                    Unit = item.UnitOfMeasure,

                    Stock = item.CurrentStockQty,

                    Threshold = item.RestockThreshold,

                    Status = GetStockStatus(item)
                })
                .ToList();

            dgvInventory.DataSource = null;

            dgvInventory.DataSource = records;

            ConfigureGridColumns();

            dgvInventory.ClearSelection();

            dgvInventory.CurrentCell = null;

            lblRecordCount.Text =
                "Showing " + records.Count +
                " of " + inventoryItems.Count +
                " inventory items";
        }

        // ==========================================
        // CONFIGURE GRID COLUMNS
        // ==========================================

        private void ConfigureGridColumns()
        {
            if (dgvInventory.Columns.Contains("ID"))
            {
                dgvInventory.Columns["ID"].Visible =
                    false;
            }

            if (dgvInventory.Columns.Contains("Item"))
            {
                dgvInventory.Columns["Item"].HeaderText =
                    "Item Name";

                dgvInventory.Columns["Item"].FillWeight =
                    200;
            }

            if (dgvInventory.Columns.Contains("Unit"))
            {
                dgvInventory.Columns["Unit"].HeaderText =
                    "Unit of Measure";

                dgvInventory.Columns["Unit"].FillWeight =
                    100;
            }

            if (dgvInventory.Columns.Contains("Stock"))
            {
                dgvInventory.Columns["Stock"].HeaderText =
                    "Available Stock";

                dgvInventory.Columns["Stock"].FillWeight =
                    100;
            }

            if (dgvInventory.Columns.Contains("Threshold"))
            {
                dgvInventory.Columns["Threshold"].HeaderText =
                    "Restock Threshold";

                dgvInventory.Columns["Threshold"].FillWeight =
                    110;
            }

            if (dgvInventory.Columns.Contains("Status"))
            {
                dgvInventory.Columns["Status"].FillWeight =
                    120;
            }
        }

        // ==========================================
        // SEARCH TEXT CHANGED
        // ==========================================

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // STOCK STATUS FILTER CHANGED
        // ==========================================

        private void cmbStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // CLEAR SEARCH AND FILTER
        // ==========================================

        private void btnClear_Click(
            object sender, EventArgs e)
        {
            loadingInventory = true;

            txtSearch.Clear();

            cmbStatus.SelectedIndex = 0;

            loadingInventory = false;

            Execute(() => ApplyFilters());
        }

        // ==========================================
        // REFRESH INVENTORY
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadInventory();
        }

        // ==========================================
        // STOCK STATUS COLORS
        // ==========================================

        private void dgvInventory_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.Value == null)
            {
                return;
            }

            string column =
                dgvInventory.Columns[
                    e.ColumnIndex].Name;

            if (column != "Status")
                return;

            string status =
                Convert.ToString(e.Value);

            switch (status)
            {
                case "Available":

                    e.CellStyle.ForeColor =
                        Color.DarkGreen;

                    e.CellStyle.BackColor =
                        Color.FromArgb(232, 245, 233);

                    break;

                case "Low Stock":

                    e.CellStyle.ForeColor =
                        Color.DarkOrange;

                    e.CellStyle.BackColor =
                        Color.FromArgb(255, 248, 225);

                    break;

                case "Out of Stock":

                    e.CellStyle.ForeColor =
                        Theme.Red;

                    e.CellStyle.BackColor =
                        Color.FromArgb(255, 240, 242);

                    break;
            }
        }

        // ==========================================
        // OPEN TRANSACTION HISTORY
        // ==========================================

        private void btnHistory_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (!currentUser.IsAdmin)
                {
                    throw new UnauthorizedAccessException(
                        "Administrator access is required.");
                }

                using (FrmInventoryHistory form =
                    new FrmInventoryHistory(currentUser))
                {
                    form.ShowDialog(this);
                }

                LoadInventory();
            });
        }

        // ==========================================
        // CLOSE INVENTORY
        // ==========================================

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}
