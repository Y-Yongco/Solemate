using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SolemateInventoryApp;

namespace SolemateSystem
{
    public partial class FrmAdminDashboard : Form
    {
        private readonly SessionUser currentUser;


        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmAdminDashboard()
        {
            InitializeComponent();
        }

        public FrmAdminDashboard(SessionUser user)
            : this()
        {
            if (user == null || user.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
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

        private void FrmAdminDashboard_Load(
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
                "Administrator";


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
        // DASHBOARD STATISTICS
        // ==========================================

        private void ShowDashboard()
        {
            Execute(() =>
            {
                DataTable requests =
                    new SolematePurchasing.Data.RfWorkflow(currentUser.EmployeeId).Requests(false);


                var inventory =
                    Database.GetInventory();

                int pendingRequests =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"])
                        == "Submitted");


                lblTotalRequests.Text =
                    requests.Rows.Count.ToString();

                lblPendingRequests.Text =
                    pendingRequests.ToString();

                lblInventoryItems.Text =
                    inventory.Count.ToString();

                lblPendingRestocks.Text =
                    (requests.Rows.Cast<DataRow>().Count(row => new[] { "Approved", "Ordered", "PartiallyReceived", "ReceivedPendingIssue" }.Contains(Convert.ToString(row["Status"])))).ToString();

                SetPage(
                    "Dashboard",
                    "Welcome back, " +
                    currentUser.FullName + "!",
                    "Recent RFs",
                    requests,
                    true);

                SetActiveButton(btnDashboard);
            });
        }

        // ==========================================
        // CONFIGURE DASHBOARD PAGE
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
                showStatistics ? 245 : 100;

            pnlRecords.Height = Math.Max(
                150,
                pnlContent.ClientSize.Height -
                pnlRecords.Top - 50);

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
        // USER MANAGEMENT
        // ==========================================

        private void btnUsers_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser.Role != "Admin")
                {
                    throw new UnauthorizedAccessException(
                        "Administrator access is required.");
                }

                using (FrmUserManagement form =
                    new FrmUserManagement(currentUser))
                {
                    form.ShowDialog(this);
                }

                ShowDashboard();
            });
        }

        // ==========================================
        // REQUISITION MANAGEMENT
        // ==========================================

        private void btnRequisitions_Click(object sender, EventArgs e)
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

        private void btnItems_Click(object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser == null || !currentUser.IsAdmin)
                    throw new UnauthorizedAccessException("Administrator access is required.");
                using (var form = new FrmMasterDataManagement(currentUser))
                    form.ShowDialog(this);
                ShowDashboard();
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

                SessionContext.SignIn(
                    currentUser.EmployeeId,
                    currentUser.FullName,
                    currentUser.Role);

                // Replace MainDashboardForm with your actual form class in SolemateInventoryApp if needed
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
        // WORKFLOW HISTORY
        // ==========================================

        private void btnHistory_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser.Role != "Admin")
                {
                    throw new UnauthorizedAccessException(
                        "Administrator access is required.");
                }

                using (FrmWorkflowHistory form =
                    new FrmWorkflowHistory(currentUser))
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
                case "User Management":
                    btnUsers_Click(sender, e);
                    break;

                case "Inventory":
                    btnInventory_Click(sender, e);
                    break;

                case "Purchasing":
                    btnPurchasing_Click(sender, e);
                    break;

                case "Notifications":
                    btnNotifications_Click(sender, e);
                    break;

                case "Workflow History":
                    btnHistory_Click(sender, e);
                    break;

                

                default:
                    ShowDashboard();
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