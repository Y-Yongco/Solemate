using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SolemateInventoryApp;

namespace SolemateSystem
{
    public partial class FrmStaffDashboard : Form
    {
        private readonly SessionUser currentUser;


        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmStaffDashboard()
        {
            InitializeComponent();
        }

        public FrmStaffDashboard(SessionUser user)
            : this()
        {
            if (user == null || user.Role != "Staff")
            {
                throw new UnauthorizedAccessException(
                    "Staff access is required.");
            }

            currentUser = user;
            global::SolemateShared.WorkflowRefresh.Attach(this, () =>
            {
                if (lblPageTitle.Text == "Dashboard") ShowDashboard();
            }, dgvRecords, () => lblPageTitle.Text == "Dashboard");
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmStaffDashboard_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            lblUserName.Text =
                currentUser.FullName;

            lblUserRole.Text =
                "Staff";


            ShowDashboard();
        }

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
                    "Solemate System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // STAFF DASHBOARD
        // ==========================================

        private void ShowDashboard()
        {
            Execute(() =>
            {
                DataTable requests =
                    new SolematePurchasing.Data.RfWorkflow(currentUser.EmployeeId).Requests(false);

                int pending =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"])
                        == "Submitted");

                int approved =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        new[] { "Approved", "Ordered", "PartiallyReceived", "ReceivedPendingIssue", "Received", "Fulfilled", "ReceivedPendingIssue" }.Contains(Convert.ToString(row["Status"])));

                int forRevision =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"])
                        == "Returned");

                lblTotalRequests.Text =
                    requests.Rows.Count.ToString();

                lblPendingRequests.Text =
                    pending.ToString();

                lblApprovedRequests.Text =
                    approved.ToString();

                lblRevisionRequests.Text =
                    forRevision.ToString();

                SetPage(
                    "Dashboard",
                    "Welcome back, " +
                    currentUser.FullName + "!",
                    "My Recent RFs",
                    requests,
                    true);

                SetActiveButton(btnDashboard);
            });
        }

        // ==========================================
        // CONFIGURE STAFF PAGE
        // ==========================================

        private void SetPage(
            string title,
            string subtitle,
            string tableTitle,
            object dataSource,
            bool showStatistics)
        {
            lblPageTitle.Text = title;

            lblPageSubtitle.Text = subtitle;

            lblTableTitle.Text = tableTitle;

            pnlStatistics.Visible =
                showStatistics;

            pnlRecords.Top =
                showStatistics ? 245 : 110;

            pnlRecords.Height = Math.Max(
                150,
                pnlContent.ClientSize.Height -
                pnlRecords.Top - 45);

            dgvRecords.DataSource = null;

            dgvRecords.DataSource = dataSource;

            foreach (string internalColumn in new[] { "RfId", "RequesterId", "Version" })
                if (dgvRecords.Columns.Contains(internalColumn)) dgvRecords.Columns[internalColumn].Visible = false;

            if (dgvRecords.Columns.Contains("ItemId"))
            {
                dgvRecords.Columns["ItemId"].Visible =
                    false;
            }

            if (dgvRecords.Columns.Contains("ID"))
            {
                dgvRecords.Columns["ID"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode
                    .DisplayedCells;
            }

            if (dgvRecords.Columns.Contains("Approval"))
            {
                dgvRecords.Columns["Approval"].HeaderText =
                    "Approval Status";
            }

            if (dgvRecords.Columns.Contains("Fulfillment"))
            {
                dgvRecords.Columns["Fulfillment"].HeaderText =
                    "Fulfillment Status";
            }

            if (dgvRecords.Columns.Contains("RequestDate"))
            {
                dgvRecords.Columns["RequestDate"].HeaderText =
                    "Request Date";
            }

            dgvRecords.ClearSelection();

            dgvRecords.CurrentCell = null;


        }

        // ==========================================
        // ACTIVE NAVIGATION BUTTON
        // ==========================================

        private void SetActiveButton(Button selected)
        {
            foreach (Control control in pnlSidebar.Controls)
            {
                Button button = control as Button;

                if (button != null &&
                    button != btnLogout)
                {
                    button.BackColor =
                        Theme.Red;
                }
            }

            if (selected != null)
            {
                selected.BackColor =
                    Theme.DarkRed;
            }
        }

        // ==========================================
        // DASHBOARD
        // ==========================================

        private void btnDashboard_Click(
            object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // ==========================================
        // NEW REQUISITION
        // ==========================================

        private void btnNewRequisition_Click(object sender, EventArgs e)
        {
            Execute(() =>
            {
                using (var form = new SolematePurchasing.Forms.RfWorkspace(PurchasingIntegration.ToPurchasingSession(currentUser), false, true))
                {
                    form.ShowDialog(this);
                    ShowDashboard();
                }
            });
        }

        // ==========================================
        // MY REQUISITIONS
        // ==========================================

        private void btnMyRequests_Click(object sender, EventArgs e)
        {
            Execute(() =>
            {
                using (var form = new SolematePurchasing.Forms.RfWorkspace(PurchasingIntegration.ToPurchasingSession(currentUser), false))
                {
                    form.ShowDialog(this);
                    ShowDashboard();
                }
            });
        }

        private void btnInventory_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser == null)
                {
                    throw new UnauthorizedAccessException(
                        "Active user session is required.");
                }

                SolemateInventoryApp.SessionContext.SignIn(
                    currentUser.EmployeeId,
                    currentUser.FullName,
                    currentUser.Role);

                using (var inventoryForm = new MainDashboardForm())
                {
                    inventoryForm.ShowDialog(this);
                }

                ShowDashboard();
            });
        }

        // ==========================================
        // PURCHASING MODULE
        // ==========================================

        private void btnPurchasing_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                SetActiveButton(btnPurchasing);
                PurchasingIntegration.OpenPurchasing(this, currentUser);
                ShowDashboard();
            });
        }


        // ==========================================
        // NOTIFICATIONS
        // ==========================================

        private void btnNotifications_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                using (FrmNotifications form =
                    new FrmNotifications(currentUser))
                {
                    form.ShowDialog(this);
                }

                ShowDashboard();
            });
        }

        // ==========================================
        // REFRESH CURRENT PAGE
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            switch (lblPageTitle.Text)
            {
                case "Inventory":
                    btnInventory_Click(sender, e);
                    break;

                case "Purchasing":
                    btnPurchasing_Click(sender, e);
                    break;

                

                case "Notifications":
                    btnNotifications_Click(sender, e);
                    break;

                default:
                    ShowDashboard();
                    break;
            }
        }

        // ==========================================
        // STATUS COLORS
        // ==========================================

        private void dgvRecords_CellFormatting(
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
                dgvRecords.Columns[e.ColumnIndex].Name;

            if (column != "Approval" &&
                column != "Fulfillment" &&
                column != "Status")
            {
                return;
            }

            string status =
                Convert.ToString(e.Value);

            switch (status)
            {
                case "Approved":
                case "Completed":
                case "Available":

                    e.CellStyle.ForeColor =
                        Color.DarkGreen;

                    break;

                case "Pending":
                case "PendingRestock":
                case "Low Stock":

                    e.CellStyle.ForeColor =
                        Color.DarkOrange;

                    break;

                case "ReturnedForRevision":

                    e.CellStyle.ForeColor =
                        Theme.Red;

                    e.Value = "For Revision";

                    e.FormattingApplied = true;

                    break;

                case "Out of Stock":

                    e.CellStyle.ForeColor =
                        Theme.Red;

                    break;

                default:

                    e.CellStyle.ForeColor =
                        Theme.Text;

                    break;
            }
        }

        // ==========================================
        // LOGOUT
        // ==========================================

        private void btnLogout_Click(
            object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}