using System;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmSupplierEditor : Form
    {
        private readonly SessionUser currentUser;
        private readonly Supplier original;
        public FrmSupplierEditor() { InitializeComponent(); }
        public FrmSupplierEditor(SessionUser user, Supplier supplier) : this()
        {
            if (user == null || !user.IsAdmin) throw new UnauthorizedAccessException("Administrator access is required.");
            currentUser = user; original = supplier;
            if (supplier != null)
            {
                Text = "Edit supplier"; lblTitle.Text = "Edit supplier #" + supplier.SupplierId;
                txtName.Text = supplier.SupplierName; txtAddress.Text = supplier.Address ?? ""; txtContact.Text = supplier.ContactInfo ?? "";
            }
        }
        private void SaveSupplier(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            if (string.IsNullOrWhiteSpace(txtName.Text)) { lblError.Text = "Enter a supplier name."; txtName.Focus(); return; }
            try { Database.SaveManagedSupplier(currentUser, original, txtName.Text, txtAddress.Text, txtContact.Text); DialogResult = DialogResult.OK; }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }
    }
}
