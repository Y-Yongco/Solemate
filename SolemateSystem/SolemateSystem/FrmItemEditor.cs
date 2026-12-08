using System;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmItemEditor : Form
    {
        private readonly SessionUser currentUser;
        private readonly Item original;
        public FrmItemEditor() { InitializeComponent(); }
        public FrmItemEditor(SessionUser user, Item item) : this()
        {
            if (user == null || !user.IsAdmin) throw new UnauthorizedAccessException("Administrator access is required.");
            currentUser = user;
            original = item;
            if (item != null)
            {
                Text = "Edit item";
                lblTitle.Text = "Edit item #" + item.ItemId;
                txtName.Text = item.ItemName;
                txtUnit.Text = item.UnitOfMeasure;
                numCost.Value = item.DefaultUnitCost;
                numThreshold.Value = item.RestockThreshold;
                lblStock.Text = "Current stock: " + item.CurrentStockQty + " (read only)";
            }
        }
        private void SaveItem(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            if (string.IsNullOrWhiteSpace(txtName.Text)) { lblError.Text = "Enter an item name."; txtName.Focus(); return; }
            if (string.IsNullOrWhiteSpace(txtUnit.Text)) { lblError.Text = "Enter a unit of measure."; txtUnit.Focus(); return; }
            try
            {
                Database.SaveManagedItem(currentUser, original, txtName.Text, txtUnit.Text, numCost.Value, decimal.ToInt32(numThreshold.Value));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }
    }
}
