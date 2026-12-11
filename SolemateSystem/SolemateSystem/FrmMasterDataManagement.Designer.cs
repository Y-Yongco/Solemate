using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmMasterDataManagement
    {
        private SupplierManagementPanel supplierPanel;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private DataGridView dgvItems;
        private Label lblCount, lblMessage;
        private Button btnEdit, btnChangeStatus;

        private void InitializeComponent()
        {
            SuspendLayout();
            Theme.Setup(this, "Solemate - Master Data Management", 1000, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(820, 520);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 5 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            var header = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Red };
            var title = Theme.Label("Items", 14, 8, 400, 30, 18, true);
            title.ForeColor = Color.White;
            var subtitle = Theme.Label("Add, edit and manage the shared inventory product list.", 14, 39, 700, 24, 10, false);
            subtitle.ForeColor = Color.White;
            header.Controls.AddRange(new Control[] { title, subtitle });
            root.Controls.Add(header, 0, 0);
            var filters = new Panel { Dock = DockStyle.Fill };
            filters.Controls.Add(Theme.Label("Search name, ID or unit", 0, 5, 280, 22, 10, true));
            txtSearch = Theme.TextBox(0, 29, 300);
            filters.Controls.Add(txtSearch);
            filters.Controls.Add(Theme.Label("Status filter", 316, 5, 180, 22, 10, true));
            cmbStatus = new ComboBox { Location = new Point(316, 29), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "All statuses", "Active", "Inactive", "In stock", "Low stock", "Out of stock" });
            cmbStatus.SelectedIndex = 0;
            var refresh = Theme.SecondaryButton("Refresh", 520, 27, 100, 32);
            refresh.Click += (s, e) => RefreshItems();
            lblCount = Theme.Label("0 items", 630, 32, 135, 25, 10, false);
            filters.Controls.AddRange(new Control[] { cmbStatus, refresh, lblCount });
            root.Controls.Add(filters, 0, 1);
            dgvItems = Theme.Grid(0, 0, 100, 100);
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.AutoGenerateColumns = false;
            AddColumn("ItemId", "ID", 48, "");
            AddColumn("ItemName", "Item name", 180, "");
            AddColumn("UnitOfMeasure", "Unit", 75, "");
            AddColumn("DefaultUnitCost", "Unit cost (PHP)", 110, "N2");
            AddColumn("RestockThreshold", "Reorder level", 90, "N0");
            AddColumn("CurrentStockQty", "On hand", 80, "N0");
            AddColumn("Status", "Stock status", 110, "");
            AddColumn("LifecycleStatus", "Item status", 95, "");
            root.Controls.Add(dgvItems, 0, 2);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), WrapContents = false };
            var add = Theme.Button("+ Add item", 0, 0, 132, 38);
            btnEdit = Theme.SecondaryButton("Edit item", 0, 0, 125, 38);
            btnChangeStatus = Theme.SecondaryButton("Change status", 0, 0, 155, 38);
            var close = Theme.SecondaryButton("Close", 0, 0, 100, 38);
            actions.Controls.AddRange(new Control[] { add, btnEdit, btnChangeStatus, close });
            root.Controls.Add(actions, 0, 3);
            lblMessage = new Label { Dock = DockStyle.Fill, ForeColor = Theme.DarkRed, TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(lblMessage, 0, 4);
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var itemPage = new TabPage("Items") { BackColor = Color.White };
            var supplierPage = new TabPage("Suppliers") { BackColor = Color.White };
            itemPage.Controls.Add(root);
            supplierPage.Controls.Add(supplierPanel = new SupplierManagementPanel { Dock = DockStyle.Fill });
            tabs.TabPages.Add(itemPage);
            tabs.TabPages.Add(supplierPage);
            tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedTab == supplierPage && currentUser != null) supplierPanel.LoadSuppliers(currentUser); else if (currentUser != null) RefreshItems(); };
            Controls.Add(tabs);
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvItems.SelectionChanged += (s, e) => UpdateActions();
            dgvItems.CellFormatting += dgvItems_CellFormatting;
            add.Click += (s, e) => OpenEditor(null);
            btnEdit.Click += (s, e) => { var item = SelectedItem(); if (item != null) OpenEditor(item); };
            btnChangeStatus.Click += btnChangeStatus_Click;
            close.Click += (s, e) => Close();
            btnEdit.Enabled = btnChangeStatus.Enabled = false;
            Load += FrmMasterDataManagement_Load;
            ResumeLayout(false);
        }

        private void AddColumn(string name, string header, float weight, string format)
        {
            var column = new DataGridViewTextBoxColumn { Name = name, DataPropertyName = name, HeaderText = header,
                FillWeight = weight, MinimumWidth = 45, SortMode = DataGridViewColumnSortMode.Automatic };
            if (format.Length > 0)
            {
                column.DefaultCellStyle.Format = format;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dgvItems.Columns.Add(column);
        }
    }
}
