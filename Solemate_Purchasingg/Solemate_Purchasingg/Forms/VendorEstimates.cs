using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class VendorEstimatesForm : Form
    {
        private readonly EmployeeSession session;
        public VendorEstimatesForm() { InitializeComponent(); }
        public VendorEstimatesForm(EmployeeSession session) : this() { this.session = session; Ui.LoadLogo(logo); Shown += delegate { Ui.Safe(RefreshData); }; }
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from e in db.PurchaseEstimates join s in db.Suppliers on e.SupplierId equals s.SupplierId join i in db.Items on e.ItemId equals i.ItemId join r0 in db.Requisitions on e.RequisitionId equals (int?)r0.RequisitionId into rr from r in rr.DefaultIfEmpty() join p0 in db.PurchaseOrders on e.PurchaseOrderId equals (int?)p0.PurchaseOrderId into pp from p in pp.DefaultIfEmpty() orderby i.ItemName, e.Qty, e.UnitCost, e.EstimateId select new { e.EstimateId, e.VendorReference, s.SupplierName, i.ItemName, r.RequisitionNumber, e.Qty, e.UnitCost, TotalCost = e.Qty * e.UnitCost, e.RecordedAt, p.PoNumber })); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }
        private void btnRecord_Click(object sender, EventArgs e) { Ui.Safe(delegate { Ui.Open(this, new PurchaseRequirementsForm(session)); RefreshData(); }); }
        private void btnDraft_Click(object sender, EventArgs e) { Ui.Safe(delegate { if (string.IsNullOrWhiteSpace(txtPo.Text)) throw new InvalidOperationException("Enter a unique PO number."); Db.Execute(db => db.usp_CreateDraftFromEstimate(Convert.ToInt32(Ui.Id(grid, "EstimateId")), Convert.ToString(txtPo.Text.Trim()), Convert.ToInt32(session.Id))); MessageBox.Show("Draft created. Awaiting Admin approval."); txtPo.Clear(); RefreshData(); }); }

    }
}
