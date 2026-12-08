using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmMasterDataManagement : Form
    {
        private readonly SessionUser currentUser;
        private DataTable items;

        public FrmMasterDataManagement() { InitializeComponent(); }

        public FrmMasterDataManagement(SessionUser user) : this()
        {
            if (user == null || !user.IsAdmin) throw new UnauthorizedAccessException("Administrator access is required.");
            currentUser = user;
        }

        private void FrmMasterDataManagement_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            if (currentUser == null) { Close(); return; }
            RefreshItems();
        }

        private void RefreshItems()
        {
            try
            {
                items = Database.GetManagedItems(currentUser);
                ApplyFilter();
                lblMessage.Text = "Select an item to edit or delete. Stock is managed through inventory transactions.";
            }
            catch (Exception ex) { lblMessage.Text = ex.Message; }
        }

        private void ApplyFilter()
        {
            if (items == null) return;
            string search = txtSearch.Text.Trim();
            string status = Convert.ToString(cmbStatus.SelectedItem);
            var result = items.Clone();
            foreach (DataRow row in items.Rows)
            {
                if (status != "All statuses" && status != Convert.ToString(row["Status"])) continue;
                if (search.Length > 0 &&
                    Convert.ToString(row["ItemName"]).IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0 &&
                    Convert.ToString(row["UnitOfMeasure"]).IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0 &&
                    Convert.ToString(row["ItemId"]).IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0) continue;
                result.ImportRow(row);
            }
            dgvItems.DataSource = result;
            dgvItems.ClearSelection();
            dgvItems.CurrentCell = null;
            lblCount.Text = result.Rows.Count + " of " + items.Rows.Count + " items";
            UpdateActions();
        }

        private Item SelectedItem()
        {
            var row = dgvItems.CurrentRow == null ? null : dgvItems.CurrentRow.DataBoundItem as DataRowView;
            if (row == null || !dgvItems.CurrentRow.Selected) return null;
            return new Item
            {
                ItemId = Convert.ToInt32(row["ItemId"]), ItemName = Convert.ToString(row["ItemName"]),
                UnitOfMeasure = Convert.ToString(row["UnitOfMeasure"]), DefaultUnitCost = Convert.ToDecimal(row["DefaultUnitCost"]),
                RestockThreshold = Convert.ToInt32(row["RestockThreshold"]), CurrentStockQty = Convert.ToInt32(row["CurrentStockQty"])
            };
        }

        private void UpdateActions()
        {
            var item = SelectedItem();
            btnEdit.Enabled = item != null;
            btnDelete.Enabled = item != null && item.CurrentStockQty == 0;
        }

        private void OpenEditor(Item item)
        {
            using (var form = new FrmItemEditor(currentUser, item))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshItems();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var item = SelectedItem();
            if (item == null) return;
            if (MessageBox.Show(this, "Permanently delete '" + item.ItemName + "'? Only unused, zero-stock items can be deleted.",
                "Delete item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try { Database.DeleteManagedItem(currentUser, item); RefreshItems(); }
            catch (Exception ex) { lblMessage.Text = ex.Message; }
        }

        private void dgvItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvItems.Columns[e.ColumnIndex].Name != "Status" || e.Value == null) return;
            string status = Convert.ToString(e.Value);
            e.CellStyle.ForeColor = status == "Out of stock" ? Theme.DarkRed : status == "Low stock" ? Color.FromArgb(145, 85, 0) : Color.DarkGreen;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        }
    }
}
