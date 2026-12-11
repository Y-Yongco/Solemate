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
            LoadUnits();
            if (item != null)
            {
                Text = "Edit item";
                lblTitle.Text = "Edit item #" + item.ItemId;
                txtName.Text = item.ItemName;
                cmbUnit.SelectedItem = Database.StandardUnit(item.UnitOfMeasure);
                if (cmbUnit.SelectedIndex < 0)
                    lblError.Text = "The saved unit is nonstandard (" + item.UnitOfMeasure + "). Select a standard unit. Existing stock/history restrictions still apply.";
                numCost.Value = item.DefaultUnitCost;
                numThreshold.Value = item.RestockThreshold;
                lblStock.Text = "Current stock: " + item.CurrentStockQty + " (read only)";
            }
        }
        private void LoadUnits()
        {
            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(Database.StandardItemUnits);
            cmbUnit.SelectedIndex = original == null ? 0 : -1;
        }

        private void SaveItem(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            if (string.IsNullOrWhiteSpace(txtName.Text)) { lblError.Text = "Enter an item name."; txtName.Focus(); return; }
            if (cmbUnit.SelectedIndex < 0 || string.IsNullOrWhiteSpace(Convert.ToString(cmbUnit.SelectedItem))) { lblError.Text = "Select a unit of measure."; cmbUnit.Focus(); return; }
            try
            {
                Database.SaveManagedItem(currentUser, original, txtName.Text, Convert.ToString(cmbUnit.SelectedItem), numCost.Value, decimal.ToInt32(numThreshold.Value));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }
    }
}
