using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class DeliveryFinalizationForm : Form
    {
        private readonly int? _initialDeliveryId;

        public DeliveryFinalizationForm(int? initialDeliveryId = null)
        {
            _initialDeliveryId = initialDeliveryId;
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);

            cboFinalStatus.Items.Clear();
            cboFinalStatus.Items.AddRange(new object[] { "Completed", "Partial" });
            cboFinalStatus.SelectedIndex = 0;

            LoadDeliveries();
        }

        private void LoadDeliveries()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var deliveries = db.Deliveries
                        .OrderByDescending(d => d.DeliveryId)
                        .Select(d => new
                        {
                            d.DeliveryId,
                            Display = d.ReceivingNumber + " | " + d.DeliverySourceType + " | Status: " + d.ShipmentStatus
                        })
                        .ToList();

                    cboDelivery.DataSource = deliveries;
                    cboDelivery.DisplayMember = "Display";
                    cboDelivery.ValueMember = "DeliveryId";

                    if (_initialDeliveryId.HasValue && deliveries.Any(x => x.DeliveryId == _initialDeliveryId.Value))
                    {
                        cboDelivery.SelectedValue = _initialDeliveryId.Value;
                    }
                }

                LoadSelectedDeliveryLines();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Deliveries for Finalization Error");
            }
        }

        private void LoadSelectedDeliveryLines()
        {
            if (cboDelivery.SelectedValue == null || !int.TryParse(cboDelivery.SelectedValue.ToString(), out int deliveryId))
            {
                dgvDeliveryItems.DataSource = null;
                lblPendingBalanceSummary.Text = "Pending Balance Summary: Select a delivery.";
                return;
            }

            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var deliv = db.Deliveries.FirstOrDefault(d => d.DeliveryId == deliveryId);
                    var lines = (
                        from di in db.DeliveryItems
                        join it in db.Items on di.ItemId equals it.ItemId
                        where di.DeliveryId == deliveryId
                        select new
                        {
                            di.DeliveryItemId,
                            di.ItemId,
                            it.ItemName,
                            di.QtyExpected,
                            di.QtyAccepted,
                            di.QtyRejectedOrShort,
                            PendingBalance = Math.Max(0, di.QtyExpected - di.QtyAccepted),
                            di.ConditionStatus,
                            di.VarianceNotes
                        }).ToList();

                    dgvDeliveryItems.DataSource = lines;

                    int totalPending = lines.Sum(x => x.PendingBalance);
                    string poInfo = (deliv != null && deliv.PurchaseOrderId.HasValue)
                        ? string.Format("Linked PO #{0} remaining undelivered: {1}",
                            deliv.PurchaseOrderId.Value,
                            db.PurchaseOrderItems
                                .Where(pi => pi.PurchaseOrderId == deliv.PurchaseOrderId.Value)
                                .Sum(pi => (int?)pi.RemainingUndeliveredQty) ?? 0)
                        : "No linked PO";

                    lblPendingBalanceSummary.Text = string.Format(
                        "Current Status: {0} | Line Item Pending Balance: {1} | {2}",
                        deliv != null ? deliv.ShipmentStatus : "N/A",
                        totalPending,
                        poInfo);
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Delivery Items Error");
            }
        }

        private void cboDelivery_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedDeliveryLines();
        }

        private void btnSkipStockInClose_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin)
            {
                MessageBox.Show("Only an active Admin can skip stock-in and close a delivery.", "Admin Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDelivery.SelectedValue == null) return;
            int deliveryId = Convert.ToInt32(cboDelivery.SelectedValue);

            try
            {
                string recNo;
                using (var db = DbHelper.CreateContext())
                {
                    var d = db.Deliveries.First(x => x.DeliveryId == deliveryId);
                    recNo = d.ReceivingNumber;
                    d.ShipmentStatus = "Completed";
                    d.CheckedById = SessionContext.CurrentUserId;
                    db.SubmitChanges();
                }

                NotificationService.CreateNotification(
                    "Delivery Closed (Stock-In Skipped): " + recNo,
                    string.Format("Admin {0} skipped stock-in and marked delivery {1} as closed/completed.",
                        SessionContext.CurrentUserName, recNo),
                    "ReorderApproved",
                    recNo,
                    null,
                    SessionContext.CurrentUserId);

                MessageBox.Show(
                    string.Format("Stock-in skipped and delivery {0} marked as closed/completed.", recNo),
                    "Skip Stock-In & Close Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDeliveries();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Skip Stock-In Error");
            }
        }

        private void btnFinalizeDelivery_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin)
            {
                MessageBox.Show("Only an active Admin can finalize a delivery.", "Admin Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDelivery.SelectedValue == null || cboFinalStatus.SelectedItem == null) return;

            int deliveryId = Convert.ToInt32(cboDelivery.SelectedValue);
            string finalStatus = cboFinalStatus.SelectedItem.ToString();

            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var d = db.Deliveries.First(x => x.DeliveryId == deliveryId);
                    d.CheckedById = SessionContext.CurrentUserId;
                    db.SubmitChanges();

                    db.usp_FinalizeDelivery(deliveryId, finalStatus, SessionContext.CurrentUserId);
                }

                MessageBox.Show(
                    string.Format("Delivery finalized with status '{0}'. Any low-stock items on this delivery have been evaluated.", finalStatus),
                    "Delivery Finalized",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDeliveries();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Finalize Delivery Error");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}