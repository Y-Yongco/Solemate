using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class DeliveryMonitoringForm : Form
    {
        private readonly EmployeeSession session;
        public DeliveryMonitoringForm() { InitializeComponent(); }
        public DeliveryMonitoringForm(EmployeeSession session) : this() { this.session = session; Ui.LoadLogo(logo); Shown += delegate { Ui.Safe(RefreshData); }; }
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from p in db.PurchaseOrders join l in db.PurchaseOrderItems on p.PurchaseOrderId equals l.PurchaseOrderId join i in db.Items on l.ItemId equals i.ItemId join s in db.Suppliers on p.SupplierId equals s.SupplierId where p.ApprovalStatus == "Approved" && p.IssuedAt != null && p.PoStatus != "Cancelled" orderby p.PurchaseOrderId descending, i.ItemName select new { p.PurchaseOrderId, p.PoNumber, s.SupplierName, i.ItemName, l.QtyOrdered, l.QtyReceivedCumulative, l.RemainingUndeliveredQty, p.PoStatus, p.IssuedAt })); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }
        private void btnDetails_Click(object sender, EventArgs e) { Ui.Safe(delegate { Ui.Open(this, new DeliveryDetailsForm(session, Ui.Id(grid, "PurchaseOrderId"))); RefreshData(); }); }

    }
}
