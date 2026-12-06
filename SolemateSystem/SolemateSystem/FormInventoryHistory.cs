using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmInventoryHistory : Form
    {
        private readonly SessionUser currentUser;

        private DataTable transactionRecords;

        private bool loadingRecords;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmInventoryHistory()
        {
            InitializeComponent();
        }

        public FrmInventoryHistory(SessionUser user)
            : this()
        {
            if (user == null ||
                user.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }

            currentUser = user;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmInventoryHistory_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            loadingRecords = true;

            cmbType.Items.Clear();

            cmbType.Items.AddRange(
                new object[]
                {
                    "All Transactions",
                    "Receiving",
                    "Releasing"
                });

            cmbType.SelectedIndex = 0;

            loadingRecords = false;

            LoadTransactions();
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
                    "Inventory Transaction Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD TRANSACTIONS
        // ==========================================

        private void LoadTransactions()
        {
            Execute(() =>
            {
                loadingRecords = true;

                Cursor = Cursors.WaitCursor;

                try
                {
                    transactionRecords =
                        Database.GetInventoryTransactions(
                            currentUser);
                }
                finally
                {
                    loadingRecords = false;

                    Cursor = Cursors.Default;
                }

                ApplyFilters();
            });
        }

        // ==========================================
        // FILTER TRANSACTION RECORDS
        // ==========================================

        private void ApplyFilters()
        {
            if (loadingRecords ||
                transactionRecords == null)
            {
                return;
            }

            string search =
                txtSearch.Text.Trim();

            string type =
                Convert.ToString(
                    cmbType.SelectedItem);

            DataTable filtered =
                transactionRecords.Clone();

            foreach (DataRow row
                in transactionRecords.Rows)
            {
                string item =
                    Convert.ToString(row["Item"]);

                string reference =
                    Convert.ToString(row["Reference"]);

                string employee =
                    Convert.ToString(row["PerformedBy"]);

                string transactionType =
                    Convert.ToString(row["Type"]);

                bool matchesSearch =
                    string.IsNullOrWhiteSpace(search) ||

                    item.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||

                    reference.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||

                    employee.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0;

                bool matchesType =
                    string.IsNullOrWhiteSpace(type) ||

                    type == "All Transactions" ||

                    string.Equals(
                        transactionType,
                        type,
                        StringComparison.OrdinalIgnoreCase);

                if (matchesSearch && matchesType)
                {
                    filtered.ImportRow(row);
                }
            }

            dgvTransactions.DataSource = null;

            dgvTransactions.DataSource = filtered;

            ConfigureColumns();

            UpdateStatistics(filtered);

            dgvTransactions.ClearSelection();

            dgvTransactions.CurrentCell = null;

            lblRecordCount.Text =
                "Showing " + filtered.Rows.Count +
                " of " +
                transactionRecords.Rows.Count +
                " transactions";
        }

        // ==========================================
        // TRANSACTION STATISTICS
        // ==========================================

        private void UpdateStatistics(
            DataTable records)
        {
            long received = 0;

            long released = 0;

            foreach (DataRow row in records.Rows)
            {
                long quantity =
                    Convert.ToInt64(
                        row["QuantityChange"]);

                string type =
                    Convert.ToString(row["Type"]);

                if (type == "Receiving")
                {
                    received += Math.Abs(quantity);
                }
                else if (type == "Releasing")
                {
                    released += Math.Abs(quantity);
                }
            }

            lblTotalValue.Text =
                records.Rows.Count.ToString();

            lblReceivedValue.Text =
                "+" + received.ToString("N0");

            lblReleasedValue.Text =
                "-" + released.ToString("N0");
        }

        // ==========================================
        // GRID COLUMN CONFIGURATION
        // ==========================================

        private void ConfigureColumns()
        {
            if (dgvTransactions.Columns.Contains("ItemId"))
            {
                dgvTransactions.Columns["ItemId"]
                    .Visible = false;
            }

            if (dgvTransactions.Columns.Contains("ID"))
            {
                dgvTransactions.Columns["ID"]
                    .HeaderText = "Transaction ID";
            }

            if (dgvTransactions.Columns.Contains("Item"))
            {
                dgvTransactions.Columns["Item"]
                    .HeaderText = "Item Name";
            }

            if (dgvTransactions.Columns.Contains("Type"))
            {
                dgvTransactions.Columns["Type"]
                    .HeaderText = "Transaction Type";
            }

            if (dgvTransactions.Columns
                .Contains("QuantityChange"))
            {
                dgvTransactions.Columns["QuantityChange"]
                    .HeaderText = "Quantity Change";
            }

            if (dgvTransactions.Columns
                .Contains("PerformedBy"))
            {
                dgvTransactions.Columns["PerformedBy"]
                    .HeaderText = "Performed By";
            }

            if (dgvTransactions.Columns.Contains("Date"))
            {
                dgvTransactions.Columns["Date"]
                    .DefaultCellStyle.Format =
                    "MMM dd, yyyy hh:mm tt";
            }

            if (dgvTransactions.Columns
                .Contains("RestockAlert"))
            {
                dgvTransactions.Columns["RestockAlert"]
                    .HeaderText = "Restock Alert";
            }
        }

        // ==========================================
        // SEARCH
        // ==========================================

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // TRANSACTION TYPE FILTER
        // ==========================================

        private void cmbType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // TRANSACTION COLORS
        // ==========================================

        private void dgvTransactions_CellFormatting(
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
                dgvTransactions.Columns[
                    e.ColumnIndex].Name;

            if (column == "QuantityChange")
            {
                long quantity =
                    Convert.ToInt64(e.Value);

                if (quantity > 0)
                {
                    e.CellStyle.ForeColor =
                        Color.DarkGreen;

                    e.Value =
                        "+" + quantity.ToString();
                }
                else if (quantity < 0)
                {
                    e.CellStyle.ForeColor =
                        Theme.Red;

                    e.Value = quantity.ToString();
                }
                else
                {
                    e.Value = "0";
                }

                e.FormattingApplied = true;
            }

            if (column == "Type")
            {
                string type =
                    Convert.ToString(e.Value);

                if (type == "Receiving")
                {
                    e.CellStyle.ForeColor =
                        Color.DarkGreen;
                }
                else if (type == "Releasing")
                {
                    e.CellStyle.ForeColor =
                        Theme.Red;
                }
            }
        }

        // ==========================================
        // REFRESH
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadTransactions();
        }

        // ==========================================
        // CLOSE
        // ==========================================

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}
