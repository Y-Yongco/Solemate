using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class SupplierManagementPanel
    {
        private TextBox txtSearch;
        private DataGridView grid;
        private Label lblCount, lblMessage;
        private Button btnAdd, btnEdit, btnDelete;
        private void InitializeComponent()
        {
            SuspendLayout();
            BackColor = Color.White; Font = new Font("Segoe UI", 10);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 5 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            var header = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Red };
            var title = Theme.Label("Suppliers", 14, 8, 400, 30, 18, true); title.ForeColor = Color.White;
            var subtitle = Theme.Label("Manage suppliers used by Purchasing and purchase orders.", 14, 39, 700, 24, 10, false); subtitle.ForeColor = Color.White;
            header.Controls.AddRange(new Control[] { title, subtitle }); root.Controls.Add(header, 0, 0);
            var filters = new Panel { Dock = DockStyle.Fill };
            filters.Controls.Add(Theme.Label("Search name, ID, address or contact", 0, 5, 370, 22, 10, true));
            txtSearch = Theme.TextBox(0, 29, 350); filters.Controls.Add(txtSearch);
            var refresh = Theme.SecondaryButton("Refresh", 365, 27, 100, 32); refresh.Click += (s, e) => RefreshSuppliers();
            lblCount = Theme.Label("0 suppliers", 480, 32, 210, 25, 10, false); filters.Controls.AddRange(new Control[] { refresh, lblCount }); root.Controls.Add(filters, 0, 1);
            grid = Theme.Grid(0, 0, 100, 100); grid.Dock = DockStyle.Fill; grid.AutoGenerateColumns = false;
            AddColumn("SupplierId", "ID", 45); AddColumn("SupplierName", "Supplier name", 170); AddColumn("Address", "Address", 220); AddColumn("ContactInfo", "Contact information", 160);
            root.Controls.Add(grid, 0, 2);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), WrapContents = false };
            btnAdd = Theme.Button("+ Add supplier", 0, 0, 145, 38); btnEdit = Theme.SecondaryButton("Edit supplier", 0, 0, 145, 38);
            btnDelete = Theme.SecondaryButton("Delete supplier", 0, 0, 145, 38); var close = Theme.SecondaryButton("Close", 0, 0, 100, 38);
            actions.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, close }); root.Controls.Add(actions, 0, 3);
            lblMessage = new Label { Dock = DockStyle.Fill, ForeColor = Theme.DarkRed, TextAlign = ContentAlignment.MiddleLeft }; root.Controls.Add(lblMessage, 0, 4);
            Controls.Add(root);
            txtSearch.TextChanged += (s, e) => ApplyFilter(); grid.SelectionChanged += (s, e) => UpdateActions();
            btnAdd.Click += (s, e) => OpenEditor(null); btnEdit.Click += (s, e) => { var supplier = SelectedSupplier(); if (supplier != null) OpenEditor(supplier); };
            btnDelete.Click += DeleteSupplier; close.Click += (s, e) => { var form = FindForm(); if (form != null) form.Close(); };
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = false;
            ResumeLayout(false);
        }
        private void AddColumn(string name, string header, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = name, DataPropertyName = name, HeaderText = header, FillWeight = weight, MinimumWidth = 45, SortMode = DataGridViewColumnSortMode.Automatic });
        }
    }
}
