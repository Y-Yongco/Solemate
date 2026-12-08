using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmInventory
    {
        private System.ComponentModel.IContainer
            components = null;

        // Main panels
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlStatistics;
        private Panel pnlRecords;
        private Panel pnlFooter;

        // Statistic cards
        private Panel pnlTotal;
        private Panel pnlAvailable;
        private Panel pnlLowStock;
        private Panel pnlOutOfStock;

        // Labels
        private Label lblTitle;
        private Label lblSubtitle;

        private Label lblTotalCaption;
        private Label lblTotalValue;

        private Label lblAvailableCaption;
        private Label lblAvailableValue;

        private Label lblLowStockCaption;
        private Label lblLowStockValue;

        private Label lblOutOfStockCaption;
        private Label lblOutOfStockValue;

        private Label lblSearch;
        private Label lblStatus;
        private Label lblRecordCount;
        private Label lblLastUpdated;

        // Input controls
        private TextBox txtSearch;
        private ComboBox cmbStatus;

        // Buttons
        private Button btnRefresh;
        private Button btnClear;
        private Button btnHistory;
        private Button btnClose;

        // Inventory table
        private DataGridView dgvInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlContent = new Panel();
            this.pnlStatistics = new Panel();
            this.pnlRecords = new Panel();
            this.pnlFooter = new Panel();

            this.pnlTotal = new Panel();
            this.pnlAvailable = new Panel();
            this.pnlLowStock = new Panel();
            this.pnlOutOfStock = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblTotalCaption = new Label();
            this.lblTotalValue = new Label();

            this.lblAvailableCaption = new Label();
            this.lblAvailableValue = new Label();

            this.lblLowStockCaption = new Label();
            this.lblLowStockValue = new Label();

            this.lblOutOfStockCaption = new Label();
            this.lblOutOfStockValue = new Label();

            this.lblSearch = new Label();
            this.lblStatus = new Label();
            this.lblRecordCount = new Label();
            this.lblLastUpdated = new Label();

            this.txtSearch = new TextBox();
            this.cmbStatus = new ComboBox();

            this.btnRefresh = new Button();
            this.btnClear = new Button();
            this.btnHistory = new Button();
            this.btnClose = new Button();

            this.dgvInventory = new DataGridView();

            this.SuspendLayout();

            // ==========================================
            // HEADER
            // ==========================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 90;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "Inventory Management",
                20, 8, 850, 45,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "Monitor inventory availability.",
                23, 53, 850, 25,
                10, false);

            this.lblSubtitle.ForeColor = Color.White;

            this.pnlHeader.Controls.AddRange(
                new Control[]
                {
                    this.lblTitle,
                    this.lblSubtitle
                });

            // ==========================================
            // CONTENT PANEL
            // ==========================================

            this.pnlContent.Name = "pnlContent";

            this.pnlContent.Dock = DockStyle.Fill;

            this.pnlContent.BackColor =
                Color.FromArgb(245, 245, 245);

            this.pnlContent.AutoScroll = true;

            this.pnlContent.AutoScrollMinSize =
                new Size(960, 490);

            // ==========================================
            // STATISTICS PANEL
            // ==========================================

            this.pnlStatistics.Name = "pnlStatistics";

            this.pnlStatistics.Location =
                new Point(15, 15);

            this.pnlStatistics.Size =
                new Size(950, 110);

            ConfigureCard(
                this.pnlTotal,
                this.lblTotalCaption,
                this.lblTotalValue,
                "Total Items",
                0,
                Color.FromArgb(37, 37, 37));

            ConfigureCard(
                this.pnlAvailable,
                this.lblAvailableCaption,
                this.lblAvailableValue,
                "Available Items",
                240,
                Color.DarkGreen);

            ConfigureCard(
                this.pnlLowStock,
                this.lblLowStockCaption,
                this.lblLowStockValue,
                "Low Stock",
                480,
                Color.DarkOrange);

            ConfigureCard(
                this.pnlOutOfStock,
                this.lblOutOfStockCaption,
                this.lblOutOfStockValue,
                "Out of Stock",
                720,
                Color.FromArgb(200, 16, 46));

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotal,
                    this.pnlAvailable,
                    this.pnlLowStock,
                    this.pnlOutOfStock
                });

            // ==========================================
            // INVENTORY RECORDS PANEL
            // ==========================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(15, 140);

            this.pnlRecords.Size =
                new Size(950, 365);

            this.pnlRecords.BackColor = Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlRecords.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // ==========================================
            // SEARCH
            // ==========================================

            ConfigureLabel(
                this.lblSearch,
                "Search Item",
                15, 10, 350, 22,
                10, true);

            this.txtSearch.Name = "txtSearch";

            this.txtSearch.Location =
                new Point(15, 35);

            this.txtSearch.Size =
                new Size(350, 32);

            this.txtSearch.Font =
                new Font("Segoe UI", 12);

            this.txtSearch.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtSearch.MaxLength = 120;

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            // ==========================================
            // STATUS FILTER
            // ==========================================

            ConfigureLabel(
                this.lblStatus,
                "Stock Status",
                380, 10, 200, 22,
                10, true);

            this.cmbStatus.Name = "cmbStatus";

            this.cmbStatus.Location =
                new Point(380, 35);

            this.cmbStatus.Size =
                new Size(200, 32);

            this.cmbStatus.Font =
                new Font("Segoe UI", 11);

            this.cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbStatus.SelectedIndexChanged +=
                this.cmbStatus_SelectedIndexChanged;

            // ==========================================
            // CLEAR BUTTON
            // ==========================================

            ConfigureButton(
                this.btnClear,
                "Clear",
                595, 34, 100, 34);

            this.btnClear.BackColor = Color.White;

            this.btnClear.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.btnClear.FlatAppearance.BorderSize = 1;

            this.btnClear.FlatAppearance.BorderColor =
                Color.FromArgb(200, 16, 46);

            this.btnClear.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 240, 242);

            this.btnClear.Click +=
                this.btnClear_Click;

            // ==========================================
            // REFRESH BUTTON
            // ==========================================

            ConfigureButton(
                this.btnRefresh,
                "Refresh Inventory",
                710, 34, 220, 34);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ==========================================
            // INVENTORY DATA GRID
            // ==========================================

            this.dgvInventory.Name = "dgvInventory";

            this.dgvInventory.Location =
                new Point(15, 85);

            this.dgvInventory.Size =
                new Size(915, 225);

            this.dgvInventory.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.dgvInventory.BackgroundColor =
                Color.White;

            this.dgvInventory.BorderStyle =
                BorderStyle.FixedSingle;

            this.dgvInventory.ReadOnly = true;

            this.dgvInventory.AllowUserToAddRows = false;

            this.dgvInventory.AllowUserToDeleteRows = false;

            this.dgvInventory.AllowUserToResizeRows = false;

            this.dgvInventory.RowHeadersVisible = false;

            this.dgvInventory.MultiSelect = false;

            this.dgvInventory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvInventory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvInventory.EnableHeadersVisualStyles =
                false;

            this.dgvInventory.ColumnHeadersHeight = 42;

            this.dgvInventory.ColumnHeadersDefaultCellStyle
                .BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvInventory.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            this.dgvInventory.ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvInventory.ColumnHeadersDefaultCellStyle
                .WrapMode =
                DataGridViewTriState.True;

            this.dgvInventory.RowTemplate.Height = 38;

            this.dgvInventory.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvInventory.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvInventory.DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(255, 220, 226);

            this.dgvInventory.DefaultCellStyle
                .SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvInventory.AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvInventory.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvInventory.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvInventory.CellFormatting +=
                this.dgvInventory_CellFormatting;

            // ==========================================
            // RECORD COUNTER
            // ==========================================

            ConfigureLabel(
                this.lblRecordCount,
                "Showing 0 inventory items",
                15, 320, 500, 30,
                9, false);

            this.lblRecordCount.ForeColor =
                Color.Gray;

            this.lblRecordCount.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            // ==========================================
            // TRANSACTION HISTORY BUTTON
            // ==========================================

            ConfigureButton(
                this.btnHistory,
                "Transaction History",
                710, 320, 220, 32);

            this.btnHistory.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;

            this.btnHistory.Visible = false;

            this.btnHistory.Click +=
                this.btnHistory_Click;

            this.pnlRecords.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.lblStatus,
                    this.cmbStatus,
                    this.btnClear,
                    this.btnRefresh,
                    this.dgvInventory,
                    this.lblRecordCount,
                    this.btnHistory
                });

            // ==========================================
            // ADD CONTENT PANELS
            // ==========================================

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.pnlStatistics,
                    this.pnlRecords
                });

            // ==========================================
            // FOOTER
            // ==========================================

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor = Color.White;

            ConfigureLabel(
                this.lblLastUpdated,
                "Last updated: -",
                15, 17, 750, 30,
                9, false);

            this.lblLastUpdated.ForeColor =
                Color.Gray;

            ConfigureButton(
                this.btnClose,
                "Close",
                845, 12, 120, 42);

            this.btnClose.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.btnClose.Click +=
                this.btnClose_Click;

            this.pnlFooter.Controls.AddRange(
                new Control[]
                {
                    this.lblLastUpdated,
                    this.btnClose
                });

            // ==========================================
            // MAIN FORM
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(980, 690);

            this.Font =
                new Font("Segoe UI", 9);

            this.BackColor = Color.White;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmInventory";

            this.Text =
                "Solemate Management System - Inventory";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load += this.FrmInventory_Load;

            this.ResumeLayout(false);
        }

        // ==========================================
        // LABEL HELPER
        // ==========================================

        private void ConfigureLabel(
            Label label,
            string text,
            int x,
            int y,
            int width,
            int height,
            int fontSize,
            bool bold)
        {
            label.Text = text;

            label.Location =
                new Point(x, y);

            label.Size =
                new Size(width, height);

            label.Font =
                new Font(
                    "Segoe UI",
                    fontSize,
                    bold
                    ? FontStyle.Bold
                    : FontStyle.Regular);

            label.ForeColor =
                Color.FromArgb(37, 37, 37);

            label.AutoSize = false;
        }

        // ==========================================
        // BUTTON HELPER
        // ==========================================

        private void ConfigureButton(
            Button button,
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            button.Text = text;

            button.Location =
                new Point(x, y);

            button.Size =
                new Size(width, height);

            button.BackColor =
                Color.FromArgb(200, 16, 46);

            button.ForeColor = Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.UseVisualStyleBackColor = false;

            button.Cursor = Cursors.Hand;
        }

        // ==========================================
        // STATISTIC CARD HELPER
        // ==========================================

        private void ConfigureCard(
            Panel panel,
            Label caption,
            Label value,
            string title,
            int x,
            Color valueColor)
        {
            panel.Location =
                new Point(x, 0);

            panel.Size =
                new Size(230, 110);

            panel.BackColor = Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                caption,
                title,
                15, 12, 200, 25,
                10, true);

            caption.ForeColor = Color.Gray;

            ConfigureLabel(
                value,
                "0",
                15, 40, 200, 55,
                28, true);

            value.ForeColor = valueColor;

            panel.Controls.AddRange(
                new Control[]
                {
                    caption,
                    value
                });
        }
    }
}
