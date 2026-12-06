using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class DeliveryWorkflowForm : Form
    {
        private int? _activeDeliveryId;

        public DeliveryWorkflowForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            InitializeFormState();
        }

        private void InitializeFormState()
        {
            txtReceivingNo.Text = DbHelper.GenerateReferenceNumber("RCV");
            dtpDateReceived.Value = DateTime.Today;

            cboSourceType.Items.Clear();
            cboSourceType.Items.AddRange(new object[] { "Supplier", "Branch", "Internal" });
            cboSourceType.SelectedIndex = 0;

            cboCondition.Items.Clear();
            cboCondition.Items.AddRange(new object[] { "Good", "Partial", "Lacking", "Damaged" });
            cboCondition.SelectedIndex = 0;

            chkCompleteAcceptable.Checked = true;
            LoadLookups();
            LoadExistingDeliveries();
            UpdateStockAvailabilityReadout();
        }

        private void LoadLookups()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var items = db.Items
                        .OrderBy(i => i.ItemName)
                        .Select(i => new
                        {
                            i.ItemId,
                            Display = i.ItemName + " (Stock: " + i.CurrentStockQty + " " + i.UnitOfMeasure + ", Reorder: " + i.RestockThreshold + ")"
                        })
                        .ToList();

                    cboItem.DataSource = items;
                    cboItem.DisplayMember = "Display";
                    cboItem.ValueMember = "ItemId";

                    var suppliers = db.Suppliers
                        .OrderBy(s => s.SupplierName)
                        .Select(s => new { s.SupplierId, s.SupplierName })
                        .ToList();
                    suppliers.Insert(0, new { SupplierId = 0, SupplierName = "(None / Internal or Branch)" });
                    cboSupplier.DataSource = suppliers;
                    cboSupplier.DisplayMember = "SupplierName";
                    cboSupplier.ValueMember = "SupplierId";

                    var drivers = db.Employees
                        .Where(e => e.IsActive)
                        .OrderBy(e => e.FullName)
                        .Select(e => new { e.EmployeeId, Display = e.FullName + " (" + e.RoleName + ")" })
                        .ToList();
                    drivers.Insert(0, new { EmployeeId = 0, Display = "(Unassigned Driver)" });
                    cboDriver.DataSource = drivers;
                    cboDriver.DisplayMember = "Display";
                    cboDriver.ValueMember = "EmployeeId";

                    var pos = db.PurchaseOrders
                        .OrderByDescending(p => p.PurchaseOrderId)
                        .Select(p => new { p.PurchaseOrderId, Display = p.PoNumber + " [" + p.PoStatus + "]" })
                        .ToList();
                    pos.Insert(0, new { PurchaseOrderId = 0, Display = "(None / Direct Delivery)" });
                    cboPurchaseOrder.DataSource = pos;
                    cboPurchaseOrder.DisplayMember = "Display";
                    cboPurchaseOrder.ValueMember = "PurchaseOrderId";

                    var reqs = db.Requisitions
                        .OrderByDescending(r => r.RequisitionId)
                        .Select(r => new { r.RequisitionId, Display = r.RequisitionNumber + " [" + r.FulfillmentStatus + "]" })
                        .ToList();
                    reqs.Insert(0, new { RequisitionId = 0, Display = "(None)" });
                    cboRequisition.DataSource = reqs;
                    cboRequisition.DisplayMember = "Display";
                    cboRequisition.ValueMember = "RequisitionId";
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Delivery Lookups Error");
            }
        }

        private void LoadExistingDeliveries()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var list = db.Deliveries
                        .OrderByDescending(d => d.DeliveryId)
                        .Select(d => new
                        {
                            d.DeliveryId,
                            Display = d.ReceivingNumber + " | " + d.DeliverySourceType + " | " + d.ShipmentStatus
                        })
                        .ToList();

                    cboExistingDeliveries.DataSource = list;
                    cboExistingDeliveries.DisplayMember = "Display";
                    cboExistingDeliveries.ValueMember = "DeliveryId";

                    if (_activeDeliveryId.HasValue && list.Any(x => x.DeliveryId == _activeDeliveryId.Value))
                    {
                        cboExistingDeliveries.SelectedValue = _activeDeliveryId.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Deliveries Error");
            }
        }

        private void cboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockAvailabilityReadout();
        }

        private void numQtyExpected_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockAvailabilityReadout();
        }

        private void UpdateStockAvailabilityReadout()
        {
            if (cboItem.SelectedValue == null || !(cboItem.SelectedValue is int || int.TryParse(cboItem.SelectedValue.ToString(), out _)))
            {
                lblStockVerify.Text = "Stock Verification: Select an item.";
                return;
            }

            try
            {
                int itemId = Convert.ToInt32(cboItem.SelectedValue);
                int expected = (int)numQtyExpected.Value;

                using (var db = DbHelper.CreateContext())
                {
                    var item = db.Items.FirstOrDefault(i => i.ItemId == itemId);
                    if (item != null)
                    {
                        bool sufficient = item.CurrentStockQty >= expected;
                        lblStockVerify.Text = string.Format(
                            "Verified Stock: {0} {1} available | Expected: {2} | Stock Check: {3}",
                            item.CurrentStockQty,
                            item.UnitOfMeasure,
                            expected,
                            sufficient ? "SUFFICIENT" : "LOW / CHECK NEEDED");
                    }
                }
            }
            catch
            {
                // Ignore transient combo binding ticks
            }
        }

        private void btnGenerateDoc_Click(object sender, EventArgs e)
        {
            txtReceivingNo.Text = DbHelper.GenerateReferenceNumber("RCV");
            MessageBox.Show(
                "Generated new receiving document & delivery reference: " + txtReceivingNo.Text,
                "Receiving Document Generated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnDispatchInTransit_Click(object sender, EventArgs e)
        {
            try
            {
                string recNo = string.IsNullOrWhiteSpace(txtReceivingNo.Text)
                    ? DbHelper.GenerateReferenceNumber("RCV")
                    : txtReceivingNo.Text.Trim();
                txtReceivingNo.Text = recNo;

                string sourceType = cboSourceType.SelectedItem != null ? cboSourceType.SelectedItem.ToString() : "Supplier";
                int? poId = (cboPurchaseOrder.SelectedValue != null && Convert.ToInt32(cboPurchaseOrder.SelectedValue) > 0)
                    ? (int?)Convert.ToInt32(cboPurchaseOrder.SelectedValue)
                    : null;
                int? reqId = (cboRequisition.SelectedValue != null && Convert.ToInt32(cboRequisition.SelectedValue) > 0)
                    ? (int?)Convert.ToInt32(cboRequisition.SelectedValue)
                    : null;
                int? supId = (cboSupplier.SelectedValue != null && Convert.ToInt32(cboSupplier.SelectedValue) > 0)
                    ? (int?)Convert.ToInt32(cboSupplier.SelectedValue)
                    : null;
                int? drvId = (cboDriver.SelectedValue != null && Convert.ToInt32(cboDriver.SelectedValue) > 0)
                    ? (int?)Convert.ToInt32(cboDriver.SelectedValue)
                    : null;

                using (var db = DbHelper.CreateContext())
                {
                    var existing = db.Deliveries.FirstOrDefault(d => d.ReceivingNumber == recNo);
                    if (existing == null)
                    {
                        var deliv = new Delivery
                        {
                            ReceivingNumber = recNo,
                            DeliverySourceType = sourceType,
                            PurchaseOrderId = poId,
                            RequisitionId = reqId,
                            SupplierId = supId,
                            DriverId = drvId,
                            ReceivedById = SessionContext.CurrentUserId,
                            CheckedById = SessionContext.CurrentUserId,
                            DateReceived = dtpDateReceived.Value.Date,
                            ShipmentStatus = "In Transit"
                        };
                        db.Deliveries.InsertOnSubmit(deliv);
                        db.SubmitChanges();
                        _activeDeliveryId = deliv.DeliveryId;
                    }
                    else
                    {
                        existing.ShipmentStatus = "In Transit";
                        existing.DriverId = drvId;
                        existing.CheckedById = SessionContext.CurrentUserId;
                        db.SubmitChanges();
                        _activeDeliveryId = existing.DeliveryId;
                    }
                }

                NotificationService.CreateNotification(
                    "Delivery Dispatched (In Transit): " + recNo,
                    string.Format("Shipment {0} ({1}) dispatched and marked In Transit by {2}.",
                        recNo, sourceType, SessionContext.CurrentUserName),
                    "StockOut",
                    recNo,
                    null,
                    SessionContext.CurrentUserId);

                LoadExistingDeliveries();
                MessageBox.Show(
                    string.Format("Delivery {0} is now In Transit.", recNo),
                    "Shipment In Transit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Dispatch Delivery Error");
            }
        }

        private void btnLoadSelectedDelivery_Click(object sender, EventArgs e)
        {
            if (cboExistingDeliveries.SelectedValue == null) return;

            int delivId = Convert.ToInt32(cboExistingDeliveries.SelectedValue);
            using (var db = DbHelper.CreateContext())
            {
                var d = db.Deliveries.FirstOrDefault(x => x.DeliveryId == delivId);
                if (d != null)
                {
                    _activeDeliveryId = d.DeliveryId;
                    txtReceivingNo.Text = d.ReceivingNumber;
                    cboSourceType.SelectedItem = d.DeliverySourceType;
                    dtpDateReceived.Value = d.DateReceived;
                    MessageBox.Show(
                        string.Format("Loaded {0} (Current Status: {1}).", d.ReceivingNumber, d.ShipmentStatus),
                        "Delivery Loaded",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void btnProcessInspection_Click(object sender, EventArgs e)
        {
            if (!_activeDeliveryId.HasValue)
            {
                MessageBox.Show(
                    "Please generate/dispatch a delivery first (or load an existing one) so a Delivery record exists.",
                    "No Active Delivery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cboItem.SelectedValue == null)
            {
                MessageBox.Show("Please select an item to inspect.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int deliveryId = _activeDeliveryId.Value;
            int itemId = Convert.ToInt32(cboItem.SelectedValue);
            int expected = (int)numQtyExpected.Value;
            int accepted = (int)numQtyAccepted.Value;
            int rejectedOrShort = (int)numQtyRejectedShort.Value;
            string condition = cboCondition.SelectedItem != null ? cboCondition.SelectedItem.ToString() : "Good";
            string notes = txtVarianceNotes.Text.Trim();

            bool isCompleteAndAcceptable = chkCompleteAcceptable.Checked
                && string.Equals(condition, "Good", StringComparison.OrdinalIgnoreCase)
                && rejectedOrShort == 0
                && accepted >= expected;

            try
            {
                string recNo = txtReceivingNo.Text.Trim();
                int? poId = null;

                using (var db = DbHelper.CreateContext())
                {
                    var deliv = db.Deliveries.First(d => d.DeliveryId == deliveryId);
                    recNo = deliv.ReceivingNumber;
                    poId = deliv.PurchaseOrderId;
                }

                if (!isCompleteAndAcceptable)
                {
                    string discrepancySummary = string.IsNullOrWhiteSpace(notes)
                        ? string.Format("Expected {0}, Accepted {1}, Rejected/Short {2}, Condition: {3}",
                            expected, accepted, rejectedOrShort, condition)
                        : notes;

                    using (var db = DbHelper.CreateContext())
                    {
                        db.usp_LogDeliveryDiscrepancy(
                            deliveryId,
                            itemId,
                            discrepancySummary,
                            SessionContext.CurrentUserId);
                    }

                    if (accepted <= 0)
                    {
                        using (var db = DbHelper.CreateContext())
                        {
                            var line = new DeliveryItem
                            {
                                DeliveryId = deliveryId,
                                ItemId = itemId,
                                QtyExpected = expected,
                                QtyAccepted = 0,
                                QtyRejectedOrShort = rejectedOrShort > 0 ? rejectedOrShort : expected,
                                ConditionStatus = condition,
                                VarianceNotes = string.IsNullOrWhiteSpace(notes)
                                    ? "None accepted — flagged for Admin skip stock-in & closing."
                                    : notes + " [None Accepted]"
                            };
                            db.DeliveryItems.InsertOnSubmit(line);

                            var deliv = db.Deliveries.First(d => d.DeliveryId == deliveryId);
                            deliv.ShipmentStatus = "Pending Admin Review";
                            db.SubmitChanges();
                        }

                        MessageBox.Show(
                            string.Format(
                                "Discrepancy logged for {0} with 0 accepted quantity.\nStock-in is skipped; status set to 'Pending Admin Review' for Admin skip stock-in / closing.",
                                recNo),
                            "Discrepancy Logged — None Accepted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        using (var db = DbHelper.CreateContext())
                        {
                            db.usp_ReceiveDeliveryItem(
                                deliveryId,
                                itemId,
                                expected,
                                accepted,
                                rejectedOrShort,
                                condition,
                                string.IsNullOrWhiteSpace(notes) ? "Partial/Discrepancy accepted qty" : notes,
                                SessionContext.CurrentUserId);

                            var deliv = db.Deliveries.First(d => d.DeliveryId == deliveryId);
                            deliv.ShipmentStatus = "Discrepancy";
                            db.SubmitChanges();
                        }

                        MessageBox.Show(
                            string.Format(
                                "Discrepancy logged for {0}, and {1} accepted unit(s) were posted to stock, PO balance, and transaction log.\nRouted to Admin for finalization.",
                                recNo, accepted),
                            "Discrepancy Logged & Partial Stock Updated",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    using (var db = DbHelper.CreateContext())
                    {
                        db.usp_ReceiveDeliveryItem(
                            deliveryId,
                            itemId,
                            expected,
                            accepted,
                            0,
                            condition,
                            string.IsNullOrWhiteSpace(notes) ? "Complete & acceptable condition" : notes,
                            SessionContext.CurrentUserId);
                    }

                    MessageBox.Show(
                        string.Format(
                            "Accepted {0} unit(s) for {1}. Stock balance, PO balance (if linked), and transaction log updated.",
                            accepted, recNo),
                        "Accepted Quantities Confirmed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                if (poId.HasValue)
                {
                    SyncPurchaseOrderStatus(poId.Value);
                }

                LoadLookups();
                LoadExistingDeliveries();
                UpdateStockAvailabilityReadout();
                numQtyAccepted.Value = 0;
                numQtyRejectedShort.Value = 0;
                txtVarianceNotes.Clear();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Inspection & Receiving Error");
            }
        }

        private void SyncPurchaseOrderStatus(int purchaseOrderId)
        {
            using (var db = DbHelper.CreateContext())
            {
                var po = db.PurchaseOrders.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
                if (po == null) return;

                var poLines = db.PurchaseOrderItems.Where(pi => pi.PurchaseOrderId == purchaseOrderId).ToList();
                if (poLines.Count == 0) return;

                bool allCompleted = poLines.All(pi => pi.RemainingUndeliveredQty <= 0);
                bool anyReceived = poLines.Any(pi => pi.QtyReceivedCumulative > 0);

                if (allCompleted)
                {
                    po.PoStatus = "Completed";
                }
                else if (anyReceived)
                {
                    po.PoStatus = "PartiallyReceived";
                }

                db.SubmitChanges();
            }
        }

        private void btnOpenAdminFinalize_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin)
            {
                MessageBox.Show("Only an active Admin can finalize deliveries.", "Admin Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new DeliveryFinalizationForm(_activeDeliveryId))
            {
                frm.ShowDialog(this);
            }
            LoadExistingDeliveries();
            LoadLookups();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}