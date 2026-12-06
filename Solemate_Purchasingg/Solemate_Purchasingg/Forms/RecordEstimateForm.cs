using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class RecordEstimateForm : Form
    {
        private readonly EmployeeSession session;
        private readonly int itemId;
        private readonly object requisitionId;

        public RecordEstimateForm()
        {
            InitializeComponent();
        }

        public RecordEstimateForm(EmployeeSession session, DataRow need)
            : this()
        {
            this.session = session;
            Ui.LoadLogo(logo);
            itemId = Convert.ToInt32(need["ItemId"]);
            requisitionId = need["RequisitionId"];
            Text += " - " + need["ItemName"] + " / " + need["Source"];
            numQty.Value = Math.Min(numQty.Maximum, Math.Max(1, Convert.ToDecimal(need["SuggestedQty"])));
            numCost.Value = Math.Min(numCost.Maximum, Math.Max(0, Convert.ToDecimal(need["DefaultUnitCost"])));
            Shown += delegate { Ui.Safe(LoadSuppliers); };
        }

        private void LoadSuppliers()
        {
            Ui.Combo(
                cmbSupplier,
                Db.Query(db => from s in db.Suppliers orderby s.SupplierName select new { s.SupplierId, s.SupplierName }),
                "SupplierName",
                "SupplierId");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                numQty.Validate();
                numCost.Validate();
                this.Validate();

                if (cmbSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Please select a supplier.");
                    return;
                }

                int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
                int qty = Convert.ToInt32(numQty.Value);
                decimal unitCost = numCost.Value;
                string reference = txtReference.Text.Trim();
                int employeeId = Convert.ToInt32(session.Id);

                Db.Execute(db => db.usp_RecordPurchaseEstimate(
                    supplierId,
                    itemId,
                    Db.NullableInt(requisitionId),
                    qty,
                    unitCost,
                    reference,
                    employeeId));

                MessageBox.Show("Estimate saved!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Save Error");
            }
        }
    }
}