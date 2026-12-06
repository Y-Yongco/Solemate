using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class MainDeliveryForm : Form
    {
        public MainDeliveryForm()
            : this(
                SessionContext.CurrentUserId,
                SessionContext.CurrentUserName,
                SessionContext.CurrentRole)
        {
        }

        public MainDeliveryForm(int userId, string fullName, string roleName)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(roleName))
            {
                SessionContext.SetUser(userId, fullName.Trim(), roleName.Trim());
            }

            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            UpdateRoleBadge();
            RefreshDashboardData();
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

                    var itemSummaries = db.DeliveryItems
                        .GroupBy(di => di.DeliveryId)
                        .Select(g => new
                        {
                            DeliveryId = g.Key,
                            LineItemsCount = g.Count(),
                            TotalAccepted = g.Sum(x => (int?)x.QtyAccepted) ?? 0,
                            TotalDiscrepancy = g.Sum(x => (int?)x.QtyRejectedOrShort) ?? 0
                        })
                        .ToList();

                    var deliveryHeaderRows = (
                        from d in db.Deliveries
                        join empRec in db.Employees on d.ReceivedById equals empRec.EmployeeId into recGroup
                        from empRec in recGroup.DefaultIfEmpty()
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
                            ReceivedBy = empRec != null ? empRec.FullName : "Unknown"
                        })
                        .ToList();

                    var summaryLookup = itemSummaries.ToDictionary(s => s.DeliveryId);

                    var rows = deliveryHeaderRows.Select(d =>
                    {
                        summaryLookup.TryGetValue(d.DeliveryId, out var sum);
                        return new
                        {
                            d.DeliveryId,
                            d.ReceivingNumber,
                            d.DeliverySourceType,
                            d.PurchaseOrderId,
                            d.RequisitionId,
                            d.DateReceived,
                            d.ShipmentStatus,
                            d.ReceivedBy,
                            LineItemsCount = sum?.LineItemsCount ?? 0,
                            TotalAccepted = sum?.TotalAccepted ?? 0,
                            TotalDiscrepancy = sum?.TotalDiscrepancy ?? 0
                        };
                    }).ToList();

                    dgvDeliveries.DataSource = rows;
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Refresh Deliveries Error");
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
            var cellVal = dgvDeliveries.CurrentRow?.Cells["DeliveryId"]?.Value;
            if (cellVal != null && cellVal != DBNull.Value && int.TryParse(cellVal.ToString(), out int parsedId))
            {
                selectedDeliveryId = parsedId;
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