using System;
using System.Data;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class SupplierManagementPanel : UserControl
    {
        private SessionUser currentUser;
        private DataTable suppliers;
        public SupplierManagementPanel() { InitializeComponent(); }
        public void LoadSuppliers(SessionUser user)
        {
            currentUser = user;
            RefreshSuppliers();
        }
        private void RefreshSuppliers()
        {
            try
            {
                suppliers = Database.GetManagedSuppliers(currentUser);
                ApplyFilter();
                lblMessage.Text = "Select a supplier to edit or delete. Suppliers with linked records cannot be deleted.";
            }
            catch (Exception ex) { suppliers = null; grid.DataSource = null; lblCount.Text = "Unavailable"; lblMessage.Text = ex.Message; UpdateActions(); }
        }
        private void ApplyFilter()
        {
            if (suppliers == null) return;
            string term = txtSearch.Text.Trim();
            var result = suppliers.Clone();
            foreach (DataRow row in suppliers.Rows)
            {
                bool match = term.Length == 0;
                foreach (DataColumn column in suppliers.Columns)
                    if (Convert.ToString(row[column]).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) match = true;
                if (match) result.ImportRow(row);
            }
            grid.DataSource = result;
            grid.ClearSelection(); grid.CurrentCell = null;
            lblCount.Text = result.Rows.Count + " of " + suppliers.Rows.Count + " suppliers";
            UpdateActions();
        }
        private Supplier SelectedSupplier()
        {
            var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
            if (row == null || !grid.CurrentRow.Selected) return null;
            return new Supplier { SupplierId = Convert.ToInt32(row["SupplierId"]), SupplierName = Convert.ToString(row["SupplierName"]),
                Address = Convert.ToString(row["Address"]), ContactInfo = Convert.ToString(row["ContactInfo"]) };
        }
        private void UpdateActions() { btnAdd.Enabled = currentUser != null && currentUser.IsAdmin && suppliers != null; btnEdit.Enabled = btnDelete.Enabled = btnAdd.Enabled && SelectedSupplier() != null; }
        private void OpenEditor(Supplier supplier)
        {
            using (var form = new FrmSupplierEditor(currentUser, supplier))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshSuppliers();
        }
        private void DeleteSupplier(object sender, EventArgs e)
        {
            var supplier = SelectedSupplier(); if (supplier == null) return;
            if (MessageBox.Show(this, "Permanently delete '" + supplier.SupplierName + "'? Only unused suppliers can be deleted.",
                "Delete supplier", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try { Database.DeleteManagedSupplier(currentUser, supplier); RefreshSuppliers(); }
            catch (Exception ex) { lblMessage.Text = ex.Message; }
        }
    }
}
