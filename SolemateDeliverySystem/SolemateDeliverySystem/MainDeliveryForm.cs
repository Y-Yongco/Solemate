using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class MainDeliveryForm : Form
    {
        private bool _loadingUsers;

        public MainDeliveryForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            LoadActiveUsers();
            RefreshDashboardData();
        }

        private void LoadActiveUsers()
        {
            try
            {
                _loadingUsers = true;
                using (var db = DbHelper.CreateContext())
                {
                    var users = db.Employees
                        .Where(e => e.IsActive)
                        .OrderBy(e => e.EmployeeId)
                        .Select(e => new
                        {
                            e.EmployeeId,
                            Display = e.FullName + " (" + e.RoleName + ")"
                        })
                        .ToList();

                    cboActiveUser.DataSource = users;
                    cboActiveUser.DisplayMember = "Display";
                    cboActiveUser.ValueMember = "EmployeeId";

                    if (users.Any(u => u.EmployeeId == SessionContext.CurrentUserId))
                    {
                        cboActiveUser.SelectedValue = SessionContext.CurrentUserId;
                    }
                    else if (users.Count > 0)
                    {
                        var first = db.Employees.First(e => e.EmployeeId == users[0].EmployeeId);
                        SessionContext.SetUser(first.EmployeeId, first.FullName, first.RoleName);
                    }
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Active Users Error");
            }
            finally
            {
                _loadingUsers = false;
                UpdateRoleBadge();
            }
        }

        private void UpdateRoleBadge()
        {
            lblSessionInfo.Text = string.Format(
                "Active User: {0} | Role: {1}",
                SessionContext.CurrentUserName,
                SessionContext.CurrentRole);

            btnFinalizeDelivery.Enabled = SessionContext.IsAdmin;
            btnFinalizeDelivery.Text = SessionContext.IsAdmin
                ? "Finalize / Discrepancy Review (Admin)"
                : "Finalize / Review (Admin Only)";
        }

        private void RefreshDashboardData()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    int inTransitCount = db.Deliveries.Count(d => d.ShipmentStatus == "In Transit");
                    int discrepancyCount = db.Deliveries.Count(d => d.ShipmentStatus == "Discrepancy");
                    int partialCount = db.Deliveries.Count(d => d.ShipmentStatus == "Partial");
                    int completedCount = db.Deliveries.Count(d => d.ShipmentStatus == "Completed");
                    int unreadAlerts = db.Notifications.Count(n => !n.IsRead);

                    lblKpiInTransit.Text = inTransitCount.ToString();
                    lblKpiDiscrepancy.Text = discrepancyCount.ToString();
                    lblKpiPartial.Text = partialCount.ToString();
                    lblKpiCompleted.Text = completedCount.ToString();
                    lblKpiAlerts.Text = unreadAlerts.ToString();

                    btnNotifications.Text = unreadAlerts > 0
                        ? string.Format("Delivery Alerts ({0})", unreadAlerts)
                        : "Delivery Alerts";

                    var rows =
                        from d in db.Deliveries
                        join empRec in db.Employees on d.ReceivedById equals empRec.EmployeeId
                        orderby d.DeliveryId descending
                        select new
                        {
                            d.DeliveryId,
                            d.ReceivingNumber,
                            d.DeliverySourceType,
                            d.PurchaseOrderId,
                            d.RequisitionId,
                            d.DateReceived,
                            d.ShipmentStatus,
                            ReceivedBy = empRec.FullName,
                            LineItemsCount = d.DeliveryItems.Count(),
                            TotalAccepted = d.DeliveryItems.Sum(di => (int?)di.QtyAccepted) ?? 0,
                            TotalDiscrepancy = d.DeliveryItems.Sum(di => (int?)di.QtyRejectedOrShort) ?? 0
                        };

                    dgvDeliveries.DataSource = rows.ToList();
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Refresh Deliveries Error");
            }
        }

        private void cboActiveUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingUsers || cboActiveUser.SelectedValue == null) return;

            int empId = Convert.ToInt32(cboActiveUser.SelectedValue);
            using (var db = DbHelper.CreateContext())
            {
                var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == empId);
                if (emp != null)
                {
                    SessionContext.SetUser(emp.EmployeeId, emp.FullName, emp.RoleName);
                    UpdateRoleBadge();
                }
            }
        }

        private void btnDispatchReceive_Click(object sender, EventArgs e)
        {
            using (var frm = new DeliveryWorkflowForm())
            {
                frm.ShowDialog(this);
            }
            RefreshDashboardData();
        }

        private void btnFinalizeDelivery_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin)
            {
                MessageBox.Show(
                    "Only an active Admin can finalize deliveries or handle skip-stock-in / pending-balance actions.",
                    "Admin Access Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int? selectedDeliveryId = null;
            if (dgvDeliveries.CurrentRow != null && dgvDeliveries.CurrentRow.Cells["DeliveryId"] != null)
            {
                selectedDeliveryId = Convert.ToInt32(dgvDeliveries.CurrentRow.Cells["DeliveryId"].Value);
            }

            using (var frm = new DeliveryFinalizationForm(selectedDeliveryId))
            {
                frm.ShowDialog(this);
            }
            RefreshDashboardData();
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            using (var frm = new DeliveryNotificationsForm())
            {
                frm.ShowDialog(this);
            }
            RefreshDashboardData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDashboardData();
        }
    }
}