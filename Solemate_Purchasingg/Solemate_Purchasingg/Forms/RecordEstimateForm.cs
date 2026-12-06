using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class RecordEstimateForm : Form
    {
        private readonly EmployeeSession session;
        public RecordEstimateForm() { InitializeComponent(); }
        public RecordEstimateForm(EmployeeSession session, DataRow need) : this() { this.session = session; Ui.LoadLogo(logo); itemId = Convert.ToInt32(need["ItemId"]); requisitionId = need["RequisitionId"]; Text += " - " + need["ItemName"] + " / " + need["Source"]; numQty.Value = Math.Min(numQty.Maximum, Math.Max(1, Convert.ToDecimal(need["SuggestedQty"]))); numCost.Value = Math.Min(numCost.Maximum, Math.Max(0, Convert.ToDecimal(need["DefaultUnitCost"]))); Shown += delegate { Ui.Safe(LoadSuppliers); }; }
        private readonly int itemId;
        private readonly object requisitionId;
        private void LoadSuppliers() { Ui.Combo(cmbSupplier, Db.Query(db => from s in db.Suppliers orderby s.SupplierName select new { s.SupplierId, s.SupplierName }), "SupplierName", "SupplierId"); }
        private void btnSave_Click(object sender, EventArgs e) { Ui.Safe(delegate { if (cmbSupplier.SelectedValue == null) throw new InvalidOperationException("Select a supplier."); Db.Execute(db => db.usp_RecordPurchaseEstimate(Convert.ToInt32(cmbSupplier.SelectedValue), Convert.ToInt32(itemId), Db.NullableInt(requisitionId), Convert.ToInt32((int)numQty.Value), numCost.Value, Convert.ToString(txtReference.Text.Trim()), Convert.ToInt32(session.Id))); DialogResult = DialogResult.OK; Close(); }); }

    }
}
