using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmWorkflowHistory : Form
    {
        private readonly SessionUser currentUser;

        private DataTable workflowRecords;

        private bool loadingRecords;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmWorkflowHistory()
        {
            InitializeComponent();
        }

        public FrmWorkflowHistory(SessionUser user)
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

        private void FrmWorkflowHistory_Load(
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

            cmbDateFilter.Items.Clear();

            cmbDateFilter.Items.AddRange(
                new object[]
                {
                    "All Dates",
                    "Today",
                    "Last 7 Days",
                    "Last 30 Days"
                });

            cmbDateFilter.SelectedIndex = 0;

            loadingRecords = false;

            ClearDetails();

            LoadWorkflowHistory();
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
                    "Workflow History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD WORKFLOW RECORDS
        // ==========================================

        private void LoadWorkflowHistory()
        {
            Execute(() =>
            {
                loadingRecords = true;

                Cursor = Cursors.WaitCursor;

                try
                {
                    workflowRecords =
                        Database.GetWorkflowLogs(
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
        // UPDATE STATISTICS
        // ==========================================

        private void UpdateStatistics()
        {
            if (workflowRecords == null)
                return;

            lblTotalValue.Text =
                workflowRecords.Rows.Count
                    .ToString();

            lblTodayValue.Text =
                workflowRecords.Rows
                    .Cast<DataRow>()
                    .Count(row =>
                        Convert.ToDateTime(
                            row["Date"]).Date ==
                        DateTime.Today)
                    .ToString();
        }

        // ==========================================
        // DATE FILTER
        // ==========================================

        private bool MatchesDate(
            DateTime date,
            string filter)
        {
            DateTime today = DateTime.Today;

            switch (filter)
            {
                case "Today":

                    return date.Date == today;

                case "Last 7 Days":

                    return date.Date >=
                        today.AddDays(-6) &&
                        date.Date <= today;

                case "Last 30 Days":

                    return date.Date >=
                        today.AddDays(-29) &&
                        date.Date <= today;

                default:

                    return true;
            }
        }

        // ==========================================
        // SEARCH AND FILTER RECORDS
        // ==========================================

        private void ApplyFilters()
        {
            if (loadingRecords ||
                workflowRecords == null)
            {
                return;
            }

            string search =
                txtSearch.Text.Trim();

            string selectedFilter =
                Convert.ToString(
                    cmbDateFilter.SelectedItem);

            DataTable filtered =
                workflowRecords.Clone();

            foreach (DataRow row
                in workflowRecords.Rows)
            {
                string description =
                    Convert.ToString(
                        row["Description"]);

                string id =
                    Convert.ToString(row["ID"]);

                DateTime date =
                    Convert.ToDateTime(row["Date"]);

                bool matchesSearch =
                    string.IsNullOrWhiteSpace(search) ||

                    description.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||

                    id.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0;

                bool matchesDate =
                    MatchesDate(
                        date,
                        selectedFilter);

                if (matchesSearch &&
                    matchesDate)
                {
                    filtered.ImportRow(row);
                }
            }

            loadingRecords = true;

            try
            {
                dgvHistory.DataSource = null;

                dgvHistory.DataSource = filtered;

                ConfigureColumns();

                dgvHistory.ClearSelection();

                dgvHistory.CurrentCell = null;
            }
            finally
            {
                loadingRecords = false;
            }

            lblRecordCount.Text =
                "Showing " +
                filtered.Rows.Count +
                " of " +
                workflowRecords.Rows.Count +
                " activities";

            ClearDetails();
        }

        // ==========================================
        // CONFIGURE GRID COLUMNS
        // ==========================================

        private void ConfigureColumns()
        {
            if (dgvHistory.Columns.Contains("ID"))
            {
                var column =
                    dgvHistory.Columns["ID"];

                column.HeaderText = "Log ID";

                column.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                column.Width = 75;
            }

            if (dgvHistory.Columns.Contains("Description"))
            {
                var column =
                    dgvHistory.Columns["Description"];

                column.HeaderText =
                    "Activity Description";

                column.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                column.MinimumWidth = 250;

                column.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;
            }

            if (dgvHistory.Columns.Contains("Date"))
            {
                var column =
                    dgvHistory.Columns["Date"];

                column.HeaderText =
                    "Date and Time";

                column.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                column.Width = 185;

                column.DefaultCellStyle.Format =
                    "MMM dd, yyyy hh:mm tt";
            }
        }

        // ==========================================
        // GET SELECTED ACTIVITY
        // ==========================================

        private DataRowView GetSelectedActivity()
        {
            if (dgvHistory.SelectedRows.Count != 1)
                return null;

            return dgvHistory.SelectedRows[0]
                .DataBoundItem as DataRowView;
        }

        // ==========================================
        // CLEAR DETAILS
        // ==========================================

        private void ClearDetails()
        {
            lblLogIdValue.Text = "-";

            lblDateValue.Text = "-";

            txtDescription.Text =
                "Select an activity to view its full description.";
        }

        // ==========================================
        // DISPLAY SELECTED ACTIVITY
        // ==========================================

        private void DisplaySelectedActivity()
        {
            if (loadingRecords)
                return;

            DataRowView row =
                GetSelectedActivity();

            if (row == null)
            {
                ClearDetails();
                return;
            }

            lblLogIdValue.Text =
                Convert.ToString(row["ID"]);

            lblDateValue.Text =
                Convert.ToDateTime(row["Date"])
                    .ToString("MMMM dd, yyyy hh:mm tt");

            txtDescription.Text =
                Convert.ToString(
                    row["Description"]);
        }

        // ==========================================
        // GRID SELECTION EVENT
        // ==========================================

        private void dgvHistory_SelectionChanged(
            object sender, EventArgs e)
        {
            Execute(() =>
                DisplaySelectedActivity());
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
        // DATE FILTER EVENT
        // ==========================================

        private void cmbDateFilter_SelectedIndexChanged(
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

                cmbDateFilter.SelectedIndex = 0;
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
            LoadWorkflowHistory();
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
