using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmInventoryHistory
    {
        private System.ComponentModel.IContainer
            components = null;

        // Panels
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlStatistics;
        private Panel pnlRecords;
        private Panel pnlFooter;

        private Panel pnlTotal;
        private Panel pnlReceived;
        private Panel pnlReleased;

        // Labels
        private Label lblTitle;
        private Label lblSubtitle;

        private Label lblTotalCaption;
        private Label lblTotalValue;

        private Label lblReceivedCaption;
        private Label lblReceivedValue;

        private Label lblReleasedCaption;
        private Label lblReleasedValue;

        private Label lblSearch;
        private Label lblType;
        private Label lblRecordCount;

        // Input controls
        private TextBox txtSearch;
        private ComboBox cmbType;

        // Buttons
        private Button btnRefresh;
        private Button btnClose;

        // Transaction grid
        private DataGridView dgvTransactions;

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
            this.pnlReceived = new Panel();
            this.pnlReleased = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblTotalCaption = new Label();
            this.lblTotalValue = new Label();

            this.lblReceivedCaption = new Label();
            this.lblReceivedValue = new Label();

            this.lblReleasedCaption = new Label();
            this.lblReleasedValue = new Label();

            this.lblSearch = new Label();
            this.lblType = new Label();
            this.lblRecordCount = new Label();

            this.txtSearch = new TextBox();
            this.cmbType = new ComboBox();

            this.btnRefresh = new Button();
            this.btnClose = new Button();

            this.dgvTransactions = new DataGridView();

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
                "Inventory Transaction History",
                20, 8, 900, 45,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "Monitor recorded inventory movements.",
                23, 53, 900, 25,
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
                new Size(980, 490);

            // ==========================================
            // STATISTICS
            // ==========================================

            this.pnlStatistics.Location =
                new Point(15, 15);

            this.pnlStatistics.Size =
                new Size(970, 110);

            ConfigureCard(
                this.pnlTotal,
                this.lblTotalCaption,
                this.lblTotalValue,
                "Total Transactions",
                0,
                Color.FromArgb(37, 37, 37));

            ConfigureCard(
                this.pnlReceived,
                this.lblReceivedCaption,
                this.lblReceivedValue,
                "Quantity Received",
                325,
                Color.DarkGreen);

            ConfigureCard(
                this.pnlReleased,
                this.lblReleasedCaption,
                this.lblReleasedValue,
                "Quantity Released",
                650,
                Color.FromArgb(200, 16, 46));

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotal,
                    this.pnlReceived,
                    this.pnlReleased
                });

            // ==========================================
            // TRANSACTION RECORDS PANEL
            // ==========================================

            this.pnlRecords.Location =
                new Point(15, 140);

            this.pnlRecords.Size =
                new Size(970, 365);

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
                "Search Item, Reference or Employee",
                15, 10, 500, 22,
                10, true);

            this.txtSearch.Name = "txtSearch";

            this.txtSearch.Location =
                new Point(15, 35);

            this.txtSearch.Size =
                new Size(500, 32);

            this.txtSearch.Font =
                new Font("Segoe UI", 12);

            this.txtSearch.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            // ==========================================
            // TRANSACTION TYPE
            // ==========================================

            ConfigureLabel(
                this.lblType,
                "Transaction Type",
                535, 10, 250, 22,
                10, true);

            this.cmbType.Name = "cmbType";

            this.cmbType.Location =
                new Point(535, 35);

            this.cmbType.Size =
                new Size(250, 32);

            this.cmbType.Font =
                new Font("Segoe UI", 11);

            this.cmbType.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbType.SelectedIndexChanged +=
                this.cmbType_SelectedIndexChanged;

            // ==========================================
            // REFRESH BUTTON
            // ==========================================

            ConfigureButton(
                this.btnRefresh,
                "Refresh",
                805, 34, 145, 34);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ==========================================
            // TRANSACTION DATA GRID
            // ==========================================

            this.dgvTransactions.Name =
                "dgvTransactions";

            this.dgvTransactions.Location =
                new Point(15, 85);

            this.dgvTransactions.Size =
                new Size(935, 225);

            this.dgvTransactions.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.dgvTransactions.BackgroundColor =
                Color.White;

            this.dgvTransactions.BorderStyle =
                BorderStyle.FixedSingle;

            this.dgvTransactions.ReadOnly = true;

            this.dgvTransactions.AllowUserToAddRows =
                false;

            this.dgvTransactions.AllowUserToDeleteRows =
                false;

            this.dgvTransactions.AllowUserToResizeRows =
                false;

            this.dgvTransactions.RowHeadersVisible =
                false;

            this.dgvTransactions.MultiSelect = false;

            this.dgvTransactions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .DisplayedCells;

            this.dgvTransactions.ScrollBars =
                ScrollBars.Both;

            this.dgvTransactions.EnableHeadersVisualStyles =
                false;

            this.dgvTransactions.ColumnHeadersHeight =
                42;

            this.dgvTransactions
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvTransactions
                .ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.dgvTransactions
                .ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvTransactions.RowTemplate.Height =
                38;

            this.dgvTransactions.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvTransactions.DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(255, 220, 226);

            this.dgvTransactions.DefaultCellStyle
                .SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvTransactions
                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvTransactions.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;

            this.dgvTransactions.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvTransactions.CellFormatting +=
                this.dgvTransactions_CellFormatting;

            // ==========================================
            // RECORD COUNTER
            // ==========================================

            ConfigureLabel(
                this.lblRecordCount,
                "Showing 0 transactions",
                15, 320, 800, 30,
                9, false);

            this.lblRecordCount.ForeColor =
                Color.Gray;

            this.lblRecordCount.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            this.pnlRecords.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.lblType,
                    this.cmbType,
                    this.btnRefresh,
                    this.dgvTransactions,
                    this.lblRecordCount
                });

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.pnlStatistics,
                    this.pnlRecords
                });

            // ==========================================
            // FOOTER
            // ==========================================

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor = Color.White;

            ConfigureButton(
                this.btnClose,
                "Close",
                865, 12, 120, 42);

            this.btnClose.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.btnClose.Click +=
                this.btnClose_Click;

            this.pnlFooter.Controls.Add(
                this.btnClose);

            // ==========================================
            // MAIN FORM
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(1000, 690);

            this.Font =
                new Font("Segoe UI", 9);

            this.BackColor = Color.White;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmInventoryHistory";

            this.Text =
                "Solemate Management System - " +
                "Inventory Transaction History";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmInventoryHistory_Load;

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
                new Size(320, 110);

            panel.BackColor = Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                caption,
                title,
                15, 12, 290, 25,
                10, true);

            caption.ForeColor = Color.Gray;

            ConfigureLabel(
                value,
                "0",
                15, 40, 290, 55,
                26, true);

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
