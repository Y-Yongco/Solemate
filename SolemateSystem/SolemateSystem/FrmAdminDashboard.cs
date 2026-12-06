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

        private Button btnReviewRequest;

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

            InitializeReviewButton();

            ShowDashboard();
        }

        // ==========================================
        // CREATE REVIEW REQUEST BUTTON
        // ==========================================

        private void InitializeReviewButton()
        {
            btnReviewRequest = new Button();

            btnReviewRequest.Name =
                "btnReviewRequest";

            btnReviewRequest.Text =
                "Review Request";

            btnReviewRequest.Size =
                new Size(155, 36);

            btnReviewRequest.Location =
                new Point(
                    btnRefresh.Left - 165,
                    btnRefresh.Top);

            btnReviewRequest.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            btnReviewRequest.BackColor =
                Theme.Red;

            btnReviewRequest.ForeColor =
                Color.White;

            btnReviewRequest.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            btnReviewRequest.FlatStyle =
                FlatStyle.Flat;

            btnReviewRequest.FlatAppearance.BorderSize =
                0;

            btnReviewRequest.Cursor =
                Cursors.Hand;

            btnReviewRequest.UseVisualStyleBackColor =
                false;

            btnReviewRequest.Visible = false;

            btnReviewRequest.Enabled = false;

            btnReviewRequest.Click +=
                btnReviewRequest_Click;

            // Prevent the table title from overlapping
            // the new action button.

            lblTableTitle.Width = Math.Max(
                100,
                btnReviewRequest.Left -
                lblTableTitle.Left - 10);

            pnlRecords.Controls.Add(
                btnReviewRequest);

            btnReviewRequest.BringToFront();

            dgvRecords.SelectionChanged +=
                dgvRecords_SelectionChanged;

            dgvRecords.CellDoubleClick +=
                dgvRecords_CellDoubleClick;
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
                    Database.GetRequests(currentUser);

                DataTable restocks =
                    Database.GetRestocks(currentUser);

                var inventory =
                    Database.GetInventory();

                int pendingRequests =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Approval"])
                        == "Pending");

                int pendingRestocks =
                    restocks.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Status"])
                        == "PendingRestock");

                lblTotalRequests.Text =
                    requests.Rows.Count.ToString();

                lblPendingRequests.Text =
                    pendingRequests.ToString();

                lblInventoryItems.Text =
                    inventory.Count.ToString();

                lblPendingRestocks.Text =
                    pendingRestocks.ToString();

                SetPage(
                    "Dashboard",
                    "Welcome back, " +
                    currentUser.FullName + "!",
                    "Recent Requisitions",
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

            if (btnReviewRequest != null)
            {
                btnReviewRequest.Visible =
                    title == "Requisition Management";

                btnReviewRequest.Enabled = false;
            }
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

        private void btnRequisitions_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                SetPage(
                    "Requisition Management",
                    "Select a pending requisition to review.",
                    "All Requisitions",
                    Database.GetRequests(currentUser),
                    false);

                SetActiveButton(btnRequisitions);
            });
        }

        // ==========================================
        // GET SELECTED REQUEST
        // ==========================================

        private DataRowView GetSelectedRequest()
        {
            if (dgvRecords.SelectedRows.Count != 1)
                return null;

            return dgvRecords.SelectedRows[0]
                .DataBoundItem as DataRowView;
        }

        // ==========================================
        // REQUEST SELECTION CHANGED
        // ==========================================

        private void dgvRecords_SelectionChanged(
            object sender, EventArgs e)
        {
            if (btnReviewRequest == null)
                return;

            btnReviewRequest.Enabled = false;

            if (lblPageTitle.Text !=
                "Requisition Management")
            {
                return;
            }

            DataRowView request =
                GetSelectedRequest();

            if (request == null)
                return;

            if (!request.Row.Table.Columns
                .Contains("Approval"))
            {
                return;
            }

            string approval =
                Convert.ToString(request["Approval"]);

            btnReviewRequest.Enabled =
                approval == "Pending";
        }

        // ==========================================
        // REVIEW REQUEST BUTTON
        // ==========================================

        private void btnReviewRequest_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (lblPageTitle.Text !=
                    "Requisition Management")
                {
                    return;
                }

                DataRowView request =
                    GetSelectedRequest();

                if (request == null)
                {
                    throw new Exception(
                        "Please select a requisition.");
                }

                if (Convert.ToString(request["Approval"])
                    != "Pending")
                {
                    throw new Exception(
                        "Only pending requisitions " +
                        "can be reviewed.");
                }

                int requestId =
                    Convert.ToInt32(request["ID"]);

                using (FrmRequisitionReview form =
                    new FrmRequisitionReview(
                        currentUser,
                        requestId))
                {
                    form.ShowDialog(this);
                }

                btnRequisitions_Click(sender, e);
            });
        }

        // ==========================================
        // DOUBLE CLICK REQUEST
        // ==========================================

        private void dgvRecords_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (lblPageTitle.Text ==
                "Requisition Management" &&
                btnReviewRequest.Enabled)
            {
                btnReviewRequest_Click(sender, e);
            }
        }

        // ==========================================
        // INVENTORY
        // ==========================================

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

        // ==========================================
        // DELIVERY MODULE
        // ==========================================

        private void btnDelivery_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                SetActiveButton(btnDelivery);
                DeliveryIntegration.OpenDelivery(this, currentUser);
                ShowDashboard();
            });
        }

        // ==========================================
        // RESTOCK MANAGEMENT
        // ==========================================

        private void btnRestocks_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser.Role != "Admin")
                {
                    throw new UnauthorizedAccessException(
                        "Administrator access is required.");
                }

                using (FrmRestockTracking form =
                    new FrmRestockTracking(currentUser))
                {
                    form.ShowDialog(this);
                }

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

                case "Requisition Management":
                    btnRequisitions_Click(sender, e);
                    break;

                case "Inventory":
                    btnInventory_Click(sender, e);
                    break;

                case "Purchasing":
                    btnPurchasing_Click(sender, e);
                    break;

                case "Restock Management":
                    btnRestocks_Click(sender, e);
                    break;

                case "Notifications":
                    btnNotifications_Click(sender, e);
                    break;

                case "Workflow History":
                    btnHistory_Click(sender, e);
                    break;

                case "Delivery":
                    btnDelivery_Click(sender, e);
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