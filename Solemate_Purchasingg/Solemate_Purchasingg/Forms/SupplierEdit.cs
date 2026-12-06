using SolematePurchasing.Data;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
namespace SolematePurchasing.Forms
{
    public partial class SupplierEditForm : Form
    {
        private readonly EmployeeSession session;
        public SupplierEditForm() { InitializeComponent(); }
        public SupplierEditForm(EmployeeSession session, DataRow supplier) : this() { this.session = session; Ui.LoadLogo(logo); if (supplier != null) { supplierId = supplier["SupplierId"]; txtName.Text = Convert.ToString(supplier["SupplierName"]); txtAddress.Text = Convert.ToString(supplier["Address"]); txtContact.Text = Convert.ToString(supplier["ContactInfo"]); } }
        private readonly object supplierId;
        private void btnSave_Click(object sender, EventArgs e) { Ui.Safe(delegate { Db.Execute(db => db.usp_SavePurchasingSupplier(Convert.ToInt32(session.Id), Db.NullableInt(supplierId), Convert.ToString(txtName.Text.Trim()), Convert.ToString(txtAddress.Text.Trim()), Convert.ToString(txtContact.Text.Trim()))); DialogResult = DialogResult.OK; Close(); }); }

    }
}
