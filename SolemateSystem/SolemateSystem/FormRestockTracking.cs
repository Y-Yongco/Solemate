using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmRestockTracking : Form
    {
        private readonly SessionUser currentUser;

        private DataTable restockRecords;

        private bool loadingRecords;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmRestockTracking()
        {
            InitializeComponent();
        }

        public FrmRestockTracking(SessionUser user)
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

        private void FrmRestockTracking_Load(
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

            cmbStatus.Items.Clear();

            cmbStatus.Items.AddRange(
                new object[]
                {
                    "All Statuses",
                    "Pending Restock",
                    "Completed"
                });

            cmbStatus.SelectedIndex = 0;

            loadingRecords = false;

            ClearDetails();

            LoadRestocks();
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
                    "Restock Tracking Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD RESTOCK RECORDS
        // ==========================================

        private void LoadRestocks()
        {
            Execute(() =>
            {
                loadingRecords = true;

                Cursor = Cursors.WaitCursor;

                try
                {
                    restockRecords =
                        Database.GetRestocks(
                            currentUser);

                    UpdateStatistics();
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
        // SUMMARY STATISTICS
        // ==========================================

        private void UpdateStatistics()
        {
            if (restockRecords == null)
                return;

            lblTotalValue.Text =
                restockRecords.Rows.Count.ToString();

            lblPendingValue.Text =
                restockRecords.Rows
                    .Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"]) ==
                        "PendingRestock")
                    .ToString();

            lblCompletedValue.Text =
                restockRecords.Rows
                    .Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"]) ==
                        "Completed")
                    .ToString();
        }

        // ==========================================
        // SEARCH AND FILTER
        // ==========================================

        private void ApplyFilters()
        {
            if (loadingRecords ||
                restockRecords == null)
            {
                return;
            }

            string search =
                txtSearch.Text.Trim();

            string selectedStatus =
                Convert.ToString(
                    cmbStatus.SelectedItem);

            DataTable filtered =
                restockRecords.Clone();

            foreach (DataRow row
                in restockRecords.Rows)
            {
                string reference =
                    Convert.ToString(
                        row["Reference"]);

                string item =
                    Convert.ToString(
                        row["Item"]);

                string status =
                    Convert.ToString(
                        row["Status"]);

                bool matchesSearch =
                    string.IsNullOrWhiteSpace(search) ||

                    reference.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||

                    item.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0;

                bool matchesStatus =
                    selectedStatus == "All Statuses" ||

                    string.IsNullOrWhiteSpace(
                        selectedStatus) ||

                    (selectedStatus == "Pending Restock" &&
                     status == "PendingRestock") ||

                    (selectedStatus == "Completed" &&
                     status == "Completed");

                if (matchesSearch &&
                    matchesStatus)
                {
                    filtered.ImportRow(row);
                }
            }

            loadingRecords = true;

            try
            {
                dgvRestocks.DataSource = null;

                dgvRestocks.DataSource = filtered;

                ConfigureColumns();

                dgvRestocks.ClearSelection();

                dgvRestocks.CurrentCell = null;
            }
            finally
            {
                loadingRecords = false;
            }

            lblRecordCount.Text =
                "Showing " +
                filtered.Rows.Count +
                " of " +
                restockRecords.Rows.Count +
                " restock requests";

            ClearDetails();
        }

        // ==========================================
        // CONFIGURE TABLE COLUMNS
        // ==========================================

        private void ConfigureColumns()
        {
            if (dgvRestocks.Columns.Contains("ID"))
            {
                dgvRestocks.Columns["ID"].Visible =
                    false;
            }

            if (dgvRestocks.Columns.Contains("Reference"))
            {
                dgvRestocks.Columns["Reference"]
                    .HeaderText =
                    "Requisition Reference";
            }

            if (dgvRestocks.Columns.Contains("Item"))
            {
                dgvRestocks.Columns["Item"]
                    .HeaderText =
                    "Item Name";
            }

            if (dgvRestocks.Columns.Contains("CurrentStock"))
            {
                dgvRestocks.Columns["CurrentStock"]
                    .HeaderText =
                    "Current Stock";
            }

            if (dgvRestocks.Columns.Contains("QuantityNeeded"))
            {
                dgvRestocks.Columns["QuantityNeeded"]
                    .HeaderText =
                    "Quantity Needed";
            }

            if (dgvRestocks.Columns.Contains("QuantityReceived"))
            {
                dgvRestocks.Columns["QuantityReceived"]
                    .HeaderText =
                    "Quantity Received";
            }

            if (dgvRestocks.Columns.Contains("Status"))
            {
                dgvRestocks.Columns["Status"]
                    .HeaderText =
                    "Restock Status";
            }
        }

        // ==========================================
        // GET SELECTED RESTOCK
        // ==========================================

        private DataRowView GetSelectedRestock()
        {
            if (dgvRestocks.SelectedRows.Count != 1)
                return null;

            return dgvRestocks.SelectedRows[0]
                .DataBoundItem as DataRowView;
        }

        // ==========================================
        // CLEAR SELECTED DETAILS
        // ==========================================

        private void ClearDetails()
        {
            lblReferenceValue.Text = "-";

            lblItemValue.Text = "-";

            lblStockValue.Text = "-";

            lblNeededValue.Text = "-";

            lblReceivedValue.Text = "-";

            lblRemainingValue.Text = "-";

            lblStatusValue.Text = "-";

            lblStatusValue.ForeColor =
                Color.Gray;

            lblTrackingMessage.Text =
                "Select a restock request to view its details.";

            btnSynchronize.Enabled = false;
        }

        // ==========================================
        // DISPLAY SELECTED RESTOCK
        // ==========================================

        private void DisplaySelectedRestock()
        {
            if (loadingRecords)
                return;

            DataRowView row =
                GetSelectedRestock();

            if (row == null)
            {
                ClearDetails();

                return;
            }

            string status =
                Convert.ToString(
                    row["Status"]);

            int stock =
                Convert.ToInt32(
                    row["CurrentStock"]);

            int needed =
                Convert.ToInt32(
                    row["QuantityNeeded"]);

            int received =
                Convert.ToInt32(
                    row["QuantityReceived"]);

            int remaining =
                Math.Max(0, needed - received);

            lblReferenceValue.Text =
                Convert.ToString(
                    row["Reference"]);

            lblItemValue.Text =
                Convert.ToString(
                    row["Item"]);

            lblStockValue.Text =
                stock.ToString();

            lblNeededValue.Text =
                needed.ToString();

            lblReceivedValue.Text =
                received.ToString();

            lblRemainingValue.Text =
                remaining.ToString();

            lblStatusValue.Text =
                status == "PendingRestock"
                ? "Pending Restock"
                : status;

            // ======================================
            // DISPLAY TRACKING STATUS
            // ======================================

            if (status == "Completed")
            {
                lblStatusValue.ForeColor =
                    Color.DarkGreen;

                lblTrackingMessage.Text =
                    "Receiving is marked completed. " +
                    "Synchronize to verify the linked requisition.";

                btnSynchronize.Enabled = true;
            }
            else if (status == "PendingRestock")
            {
                lblStatusValue.ForeColor =
                    Color.DarkOrange;

                if (remaining > 0)
                {
                    lblTrackingMessage.Text =
                        "Awaiting confirmed delivery. " +
                        remaining +
                        " unit(s) remain to be received.";
                }
                else
                {
                    lblTrackingMessage.Text =
                        "Required receipt quantity is recorded. " +
                        "Synchronize to verify current stock.";
                }

                btnSynchronize.Enabled = true;
            }
            else
            {
                lblStatusValue.ForeColor =
                    Color.Gray;

                lblTrackingMessage.Text =
                    "Current restock status: " + status;

                btnSynchronize.Enabled = false;
            }
        }

        // ==========================================
        // TABLE SELECTION
        // ==========================================

        private void dgvRestocks_SelectionChanged(
            object sender, EventArgs e)
        {
            Execute(() =>
                DisplaySelectedRestock());
        }

        // ==========================================
        // STATUS COLORS
        // ==========================================

        private void dgvRestocks_CellFormatting(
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
                dgvRestocks.Columns[
                    e.ColumnIndex].Name;

            if (column != "Status")
                return;

            string status =
                Convert.ToString(e.Value);

            if (status == "PendingRestock")
            {
                e.Value = "Pending Restock";

                e.CellStyle.ForeColor =
                    Color.DarkOrange;

                e.CellStyle.BackColor =
                    Color.FromArgb(255, 248, 225);

                e.FormattingApplied = true;
            }
            else if (status == "Completed")
            {
                e.CellStyle.ForeColor =
                    Color.DarkGreen;

                e.CellStyle.BackColor =
                    Color.FromArgb(232, 245, 233);
            }
        }

        // ==========================================
        // SYNCHRONIZE RESTOCK STATUS
        // ==========================================

        private void btnSynchronize_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (!currentUser.IsAdmin)
                {
                    throw new UnauthorizedAccessException(
                        "Administrator access is required.");
                }

                DataRowView row =
                    GetSelectedRestock();

                if (row == null)
                {
                    throw new Exception(
                        "Please select a restock request.");
                }

                int restockId =
                    Convert.ToInt32(
                        row["ID"]);

                DialogResult confirm =
                    MessageBox.Show(
                        "Verify the latest confirmed receiving " +
                        "and inventory records?\n\n" +
                        "This action will not modify stock quantities.",
                        "Synchronize Restock",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result =
                    Database.SynchronizeRestockStatus(
                        currentUser,
                        restockId);

                MessageBox.Show(
                    result,
                    "Restock Tracking",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadRestocks();
            });
        }

        // ==========================================
        // SEARCH EVENT
        // ==========================================

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // FILTER EVENT
        // ==========================================

        private void cmbStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplyFilters());
        }

        // ==========================================
        // CLEAR FILTERS
        // ==========================================

        private void btnClear_Click(
            object sender, EventArgs e)
        {
            loadingRecords = true;

            try
            {
                txtSearch.Clear();

                cmbStatus.SelectedIndex = 0;
            }
            finally
            {
                loadingRecords = false;
            }

            Execute(() => ApplyFilters());
        }

        // ==========================================
        // REFRESH RECORDS
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadRestocks();
        }

        // ==========================================
        // CLOSE FORM
        // ==========================================

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}
