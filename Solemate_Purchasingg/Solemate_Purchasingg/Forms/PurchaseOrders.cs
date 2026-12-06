using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class PurchaseOrdersForm : Form
    {
        private readonly EmployeeSession session;
        public PurchaseOrdersForm() { InitializeComponent(); }
        public PurchaseOrdersForm(EmployeeSession session) : this() { this.session = session; Ui.LoadLogo(logo); btnCancel.Enabled = session.IsAdmin; Shown += delegate { Ui.Safe(RefreshData); }; }
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from p in db.PurchaseOrders join s in db.Suppliers on p.SupplierId equals s.SupplierId join r0 in db.Requisitions on p.RequisitionId equals (int?)r0.RequisitionId into rr from r in rr.DefaultIfEmpty() orderby p.PurchaseOrderId descending select new { p.PurchaseOrderId, p.PoNumber, p.OrderDate, s.SupplierName, r.RequisitionNumber, p.ApprovalStatus, p.PoStatus, p.BudgetValidated, p.IssuedAt, p.ReviewNotes, TotalCost = db.PurchaseOrderItems.Where(l => l.PurchaseOrderId == p.PurchaseOrderId).Sum(l => (decimal?)(l.QtyOrdered * l.UnitCost)) ?? 0m })); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }
        private void btnIssue_Click(object sender, EventArgs e) { Ui.Safe(delegate { if (MessageBox.Show("Confirm that you have transmitted the approved PO to the vendor outside this application.", "Solemate", MessageBoxButtons.YesNo) != DialogResult.Yes) return; Db.Execute(db => db.usp_MarkPurchaseOrderIssued(Convert.ToInt32(Ui.Id(grid, "PurchaseOrderId")), Convert.ToInt32(session.Id))); RefreshData(); }); }
        private void btnCancel_Click(object sender, EventArgs e) { Ui.Safe(delegate { if (MessageBox.Show("Cancel this unreceived order?", "Solemate", MessageBoxButtons.YesNo) != DialogResult.Yes) return; Db.Execute(db => db.usp_CancelPurchaseOrder(Convert.ToInt32(Ui.Id(grid, "PurchaseOrderId")), Convert.ToInt32(session.Id))); RefreshData(); }); }
        private void btnExport_Click(object sender, EventArgs e) { Ui.Safe(delegate { ExportOrder(); }); }
        private void btnLines_Click(object sender, EventArgs e) { Ui.Safe(delegate { Ui.Open(this, new PurchaseOrderItemsForm(session, Ui.Id(grid, "PurchaseOrderId"))); RefreshData(); }); }
        private void ExportOrder()
        {
            int id = Ui.Id(grid, "PurchaseOrderId");
            var h = Db.Query(db => from p in db.PurchaseOrders join s in db.Suppliers on p.SupplierId equals s.SupplierId where p.PurchaseOrderId == id && p.ApprovalStatus == "Approved" && p.BudgetValidated && p.PoStatus != "Cancelled" select new { p.PoNumber, p.OrderDate, s.SupplierName, s.Address, s.ContactInfo });
            if (h.Rows.Count != 1) throw new InvalidOperationException("Only approved non-cancelled orders can be exported.");
            var header = h.Rows[0]; var lines = Db.Query(db => from l in db.PurchaseOrderItems join i in db.Items on l.ItemId equals i.ItemId where l.PurchaseOrderId == id select new { i.ItemName, l.QtyOrdered, l.UnitCost, Total = l.QtyOrdered * l.UnitCost });
            var sb = new StringBuilder(); sb.AppendLine("SOLEMATE - PURCHASE ORDER"); foreach (DataColumn c in h.Columns) sb.AppendLine(c.ColumnName + ": " + header[c]); sb.AppendLine(); decimal total = 0; foreach (DataRow l in lines.Rows) { sb.AppendLine(l[0] + " | Qty: " + l[1] + " | Unit cost: PHP " + l[2] + " | Total: PHP " + l[3]); total += Convert.ToDecimal(l[3]); }
            sb.AppendLine("Total: PHP " + total.ToString("N2"));
            using (var dialog = new SaveFileDialog { Filter = "Text document (*.txt)|*.txt", FileName = "PurchaseOrder.txt" }) if (dialog.ShowDialog(this) == DialogResult.OK) File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
        }

    }
}
