using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class PurchaseOrderItemsForm : Form
    {
        private readonly EmployeeSession session;
        public PurchaseOrderItemsForm() { InitializeComponent(); }
        public PurchaseOrderItemsForm(EmployeeSession session, int purchaseOrderId) : this() { this.session = session; poId = purchaseOrderId; Ui.LoadLogo(logo); Shown += delegate { Ui.Safe(RefreshData); }; }
        private readonly int poId;
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from l in db.PurchaseOrderItems join i in db.Items on l.ItemId equals i.ItemId where l.PurchaseOrderId == poId orderby i.ItemName select new { i.ItemName, l.QtyOrdered, l.UnitCost, TotalCost = l.QtyOrdered * l.UnitCost, l.QtyReceivedCumulative, l.RemainingUndeliveredQty })); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }

    }
}
