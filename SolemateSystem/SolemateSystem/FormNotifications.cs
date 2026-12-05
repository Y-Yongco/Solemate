using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmNotifications : Form
    {
        private readonly SessionUser currentUser;

        private DataTable notificationRecords;

        private bool loadingRecords;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmNotifications()
        {
            InitializeComponent();
        }

        public FrmNotifications(SessionUser user)
            : this()
        {
            if (user == null ||
                (user.Role != "Admin" &&
                 user.Role != "Staff"))
            {
                throw new UnauthorizedAccessException(
                    "Please log in first.");
            }

            currentUser = user;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmNotifications_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            lblAccount.Text =
                "Logged in as: " +
                currentUser.FullName +
                " (" + currentUser.Role + ")";

            ClearDetails();

            LoadNotifications();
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
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD NOTIFICATIONS
        // ==========================================

        private void LoadNotifications()
        {
            Execute(() =>
            {
                loadingRecords = true;

                Cursor = Cursors.WaitCursor;

                try
                {
                    notificationRecords =
                        Database.GetNotifications(
                            currentUser);

                    lblTotalValue.Text =
                        notificationRecords.Rows.Count
                            .ToString();
                }
                finally
                {
                    loadingRecords = false;

                    Cursor = Cursors.Default;
                }

                ApplySearch();
            });
        }

        // ==========================================
        // SEARCH NOTIFICATIONS
        // ==========================================

        private void ApplySearch()
        {
            if (loadingRecords ||
                notificationRecords == null)
            {
                return;
            }

            string search =
                txtSearch.Text.Trim();

            DataTable filtered =
                notificationRecords.Clone();

            foreach (DataRow row
                in notificationRecords.Rows)
            {
                string message =
                    Convert.ToString(row["Message"]);

                string date =
                    Convert.ToDateTime(row["Date"])
                        .ToString("MMM dd, yyyy hh:mm tt");

                bool matches =
                    string.IsNullOrWhiteSpace(search) ||

                    message.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||

                    date.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0;

                if (matches)
                {
                    filtered.ImportRow(row);
                }
            }

            loadingRecords = true;

            try
            {
                dgvNotifications.DataSource = null;

                dgvNotifications.DataSource = filtered;

                ConfigureColumns();

                dgvNotifications.ClearSelection();

                dgvNotifications.CurrentCell = null;
            }
            finally
            {
                loadingRecords = false;
            }

            lblRecordCount.Text =
                "Showing " +
                filtered.Rows.Count +
                " of " +
                notificationRecords.Rows.Count +
                " notifications";

            ClearDetails();
        }

        // ==========================================
        // CONFIGURE GRID COLUMNS
        // ==========================================

        private void ConfigureColumns()
        {
            if (dgvNotifications.Columns.Contains("ID"))
            {
                dgvNotifications.Columns["ID"]
                    .Visible = false;
            }

            if (dgvNotifications.Columns.Contains("Message"))
            {
                var column =
                    dgvNotifications.Columns["Message"];

                column.HeaderText =
                    "Notification Message";

                column.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                column.MinimumWidth = 250;

                column.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;
            }

            if (dgvNotifications.Columns.Contains("Date"))
            {
                var column =
                    dgvNotifications.Columns["Date"];

                column.HeaderText = "Date and Time";

                column.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                column.Width = 185;

                column.DefaultCellStyle.Format =
                    "MMM dd, yyyy hh:mm tt";
            }
        }

        // ==========================================
        // CLEAR DETAILS
        // ==========================================

        private void ClearDetails()
        {
            txtMessage.Text =
                "Select a notification to view its full message.";

            lblDateValue.Text = "-";
        }

        // ==========================================
        // GET SELECTED NOTIFICATION
        // ==========================================

        private DataRowView GetSelectedNotification()
        {
            if (dgvNotifications.SelectedRows.Count != 1)
                return null;

            return dgvNotifications.SelectedRows[0]
                .DataBoundItem as DataRowView;
        }

        // ==========================================
        // DISPLAY SELECTED NOTIFICATION
        // ==========================================

        private void DisplaySelectedNotification()
        {
            if (loadingRecords)
                return;

            DataRowView row =
                GetSelectedNotification();

            if (row == null)
            {
                ClearDetails();
                return;
            }

            txtMessage.Text =
                Convert.ToString(row["Message"]);

            lblDateValue.Text =
                Convert.ToDateTime(row["Date"])
                    .ToString("MMMM dd, yyyy hh:mm tt");
        }

        // ==========================================
        // GRID SELECTION EVENT
        // ==========================================

        private void dgvNotifications_SelectionChanged(
            object sender, EventArgs e)
        {
            Execute(() =>
                DisplaySelectedNotification());
        }

        // ==========================================
        // SEARCH EVENT
        // ==========================================

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplySearch());
        }

        // ==========================================
        // CLEAR SEARCH
        // ==========================================

        private void btnClear_Click(
            object sender, EventArgs e)
        {
            loadingRecords = true;

            try
            {
                txtSearch.Clear();
            }
            finally
            {
                loadingRecords = false;
            }

            Execute(() => ApplySearch());
        }

        // ==========================================
        // REFRESH NOTIFICATIONS
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadNotifications();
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
