using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SolemateDeliverySystem;
using SolemateInventoryApp;

namespace SolemateSystem
{
    public partial class FrmStaffDashboard : Form
    {
        private readonly SessionUser currentUser;

        private Button btnReviseRequest;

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

            InitializeRevisionButton();

            ShowDashboard();
        }

        // ==========================================
        // CREATE REVISE REQUEST BUTTON
        // ==========================================

        private void InitializeRevisionButton()
        {
            btnReviseRequest = new Button();

            btnReviseRequest.Name =
                "btnReviseRequest";

            btnReviseRequest.Text =
                "Revise Request";

            btnReviseRequest.Size =
                new Size(155, 36);

            btnReviseRequest.Location =
                new Point(
                    btnRefresh.Left - 165,
                    btnRefresh.Top);

            btnReviseRequest.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            btnReviseRequest.BackColor =
                Theme.Red;

            btnReviseRequest.ForeColor =
                Color.White;

            btnReviseRequest.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            btnReviseRequest.FlatStyle =
                FlatStyle.Flat;

            btnReviseRequest.FlatAppearance.BorderSize =
                0;

            btnReviseRequest.Cursor =
                Cursors.Hand;

            btnReviseRequest.UseVisualStyleBackColor =
                false;

            btnReviseRequest.Visible = false;

            btnReviseRequest.Enabled = false;

            btnReviseRequest.Click +=
                btnReviseRequest_Click;

            // Prevent overlapping controls.

            lblTableTitle.Width = Math.Max(
                100,
                btnReviseRequest.Left -
                lblTableTitle.Left - 10);

            pnlRecords.Controls.Add(
                btnReviseRequest);

            btnReviseRequest.BringToFront();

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
        // STAFF DASHBOARD
        // ==========================================

        private void ShowDashboard()
        {
            Execute(() =>
            {
                DataTable requests =
                    Database.GetRequests(currentUser);

                int pending =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Approval"])
                        == "Pending");

                int approved =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Approval"])
                        == "Approved");

                int forRevision =
                    requests.Rows.Cast<DataRow>()
                    .Count(row =>
                        Convert.ToString(row["Approval"])
                        == "ReturnedForRevision");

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
                    "My Recent Requisitions",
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

            if (btnReviseRequest != null)
            {
                btnReviseRequest.Visible =
                    title == "My Requisitions";

                btnReviseRequest.Enabled = false;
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
        // NEW REQUISITION
        // ==========================================

        private void btnNewRequisition_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser.Role != "Staff")
                {
                    throw new UnauthorizedAccessException(
                        "Only Staff accounts can " +
                        "submit requisitions.");
                }

                using (FrmRequisition form =
                    new FrmRequisition(currentUser))
                {
                    DialogResult result =
                        form.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        btnMyRequests_Click(sender, e);
                    }
                }
            });
        }

        // ==========================================
        // MY REQUISITIONS
        // ==========================================

        private void btnMyRequests_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                SetPage(
                    "My Requisitions",
                    "Monitor your requests and revise " +
                    "returned requisitions.",
                    "My Requisition Records",
                    Database.GetRequests(currentUser),
                    false);

                SetActiveButton(btnMyRequests);
            });
        }

        // ==========================================
        // GET SELECTED REQUISITION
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
            if (btnReviseRequest == null)
                return;

            btnReviseRequest.Enabled = false;

            if (lblPageTitle.Text != "My Requisitions")
                return;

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

            btnReviseRequest.Enabled =
                approval == "ReturnedForRevision";
        }

        // ==========================================
        // REVISE RETURNED REQUEST
        // ==========================================

        private void btnReviseRequest_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (lblPageTitle.Text != "My Requisitions")
                    return;

                DataRowView selected =
                    GetSelectedRequest();

                if (selected == null)
                {
                    throw new Exception(
                        "Please select a requisition.");
                }

                int requestId =
                    Convert.ToInt32(selected["ID"]);

                DataTable requests =
                    Database.GetRequests(currentUser);

                DataRow request =
                    requests.Rows.Cast<DataRow>()
                    .FirstOrDefault(row =>
                        Convert.ToInt32(row["ID"])
                        == requestId);

                if (request == null)
                {
                    throw new Exception(
                        "The requisition was not found.");
                }

                string approval =
                    Convert.ToString(request["Approval"]);

                if (approval != "ReturnedForRevision")
                {
                    throw new Exception(
                        "Only returned requisitions " +
                        "can be revised.");
                }

                int itemId =
                    Convert.ToInt32(request["ItemId"]);

                int quantity =
                    Convert.ToInt32(request["Quantity"]);

                string reason =
                    Convert.ToString(request["Reason"]);

                string remarks =
                    Convert.ToString(request["Remarks"]);

                using (FrmRequisition form =
                    new FrmRequisition(
                        currentUser,
                        requestId,
                        itemId,
                        quantity,
                        reason,
                        remarks))
                {
                    form.ShowDialog(this);
                }

                btnMyRequests_Click(sender, e);
            });
        }

        // ==========================================
        // DOUBLE CLICK RETURNED REQUEST
        // ==========================================

        private void dgvRecords_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (lblPageTitle.Text ==
                "My Requisitions" &&
                btnReviseRequest.Enabled)
            {
                btnReviseRequest_Click(sender, e);
            }
        }

        // ==========================================
        // VIEW INVENTORY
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
        // DELIVERY MODULE
        // ==========================================

        private void btnDelivery_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (currentUser == null)
                {
                    throw new UnauthorizedAccessException(
                        "Active user session is required.");
                }

                SetActiveButton(btnDelivery);

                using (var deliveryForm = new MainDeliveryForm(
                    currentUser.EmployeeId,
                    currentUser.FullName,
                    currentUser.Role))
                {
                    deliveryForm.ShowDialog(this);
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
        // REFRESH CURRENT PAGE
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            switch (lblPageTitle.Text)
            {
                case "My Requisitions":
                    btnMyRequests_Click(sender, e);
                    break;

                case "Inventory":
                    btnInventory_Click(sender, e);
                    break;

                case "Purchasing":
                    btnPurchasing_Click(sender, e);
                    break;

                case "Delivery":
                    btnDelivery_Click(sender, e);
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