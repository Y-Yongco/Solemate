using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmRestockTracking
    {
        private System.ComponentModel.IContainer
            components = null;

        // Main panels

        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlStatistics;
        private Panel pnlRecords;
        private Panel pnlDetails;
        private Panel pnlFooter;

        // Statistic cards

        private Panel pnlTotal;
        private Panel pnlPending;
        private Panel pnlCompleted;

        // Header labels

        private Label lblTitle;
        private Label lblSubtitle;

        // Statistic labels

        private Label lblTotalCaption;
        private Label lblTotalValue;

        private Label lblPendingCaption;
        private Label lblPendingValue;

        private Label lblCompletedCaption;
        private Label lblCompletedValue;

        // Search and table labels

        private Label lblSearch;
        private Label lblFilter;
        private Label lblRecordCount;

        // Detail labels

        private Label lblDetailsTitle;

        private Label lblReferenceCaption;
        private Label lblReferenceValue;

        private Label lblItemCaption;
        private Label lblItemValue;

        private Label lblStockCaption;
        private Label lblStockValue;

        private Label lblNeededCaption;
        private Label lblNeededValue;

        private Label lblReceivedCaption;
        private Label lblReceivedValue;

        private Label lblRemainingCaption;
        private Label lblRemainingValue;

        private Label lblStatusCaption;
        private Label lblStatusValue;

        private Label lblTrackingMessage;
        private Label lblFooter;

        // Inputs

        private TextBox txtSearch;
        private ComboBox cmbStatus;

        // Buttons

        private Button btnClear;
        private Button btnRefresh;
        private Button btnSynchronize;
        private Button btnClose;

        // Data grid

        private DataGridView dgvRestocks;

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
            this.pnlDetails = new Panel();
            this.pnlFooter = new Panel();

            this.pnlTotal = new Panel();
            this.pnlPending = new Panel();
            this.pnlCompleted = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblTotalCaption = new Label();
            this.lblTotalValue = new Label();

            this.lblPendingCaption = new Label();
            this.lblPendingValue = new Label();

            this.lblCompletedCaption = new Label();
            this.lblCompletedValue = new Label();

            this.lblSearch = new Label();
            this.lblFilter = new Label();
            this.lblRecordCount = new Label();

            this.lblDetailsTitle = new Label();

            this.lblReferenceCaption = new Label();
            this.lblReferenceValue = new Label();

            this.lblItemCaption = new Label();
            this.lblItemValue = new Label();

            this.lblStockCaption = new Label();
            this.lblStockValue = new Label();

            this.lblNeededCaption = new Label();
            this.lblNeededValue = new Label();

            this.lblReceivedCaption = new Label();
            this.lblReceivedValue = new Label();

            this.lblRemainingCaption = new Label();
            this.lblRemainingValue = new Label();

            this.lblStatusCaption = new Label();
            this.lblStatusValue = new Label();

            this.lblTrackingMessage = new Label();
            this.lblFooter = new Label();

            this.txtSearch = new TextBox();
            this.cmbStatus = new ComboBox();

            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.btnSynchronize = new Button();
            this.btnClose = new Button();

            this.dgvRestocks = new DataGridView();

            this.SuspendLayout();

            // ==========================================
            // HEADER PANEL
            // ==========================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 90;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "Restock Request Tracking",
                20, 8, 850, 45,
                24, true);

            this.lblTitle.ForeColor =
                Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "Monitor requisitions awaiting inventory replenishment.",
                23, 53, 850, 25,
                10, false);

            this.lblSubtitle.ForeColor =
                Color.White;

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
                new Size(930, 680);

            // ==========================================
            // STATISTICS PANEL
            // ==========================================

            this.pnlStatistics.Name =
                "pnlStatistics";

            this.pnlStatistics.Location =
                new Point(15, 15);

            this.pnlStatistics.Size =
                new Size(900, 100);

            ConfigureCard(
                this.pnlTotal,
                this.lblTotalCaption,
                this.lblTotalValue,
                "Total Restock Requests",
                0,
                Color.FromArgb(37, 37, 37));

            ConfigureCard(
                this.pnlPending,
                this.lblPendingCaption,
                this.lblPendingValue,
                "Pending Restocks",
                305,
                Color.DarkOrange);

            ConfigureCard(
                this.pnlCompleted,
                this.lblCompletedCaption,
                this.lblCompletedValue,
                "Completed Restocks",
                610,
                Color.DarkGreen);

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotal,
                    this.pnlPending,
                    this.pnlCompleted
                });

            // ==========================================
            // RESTOCK RECORDS PANEL
            // ==========================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(15, 130);

            this.pnlRecords.Size =
                new Size(900, 280);

            this.pnlRecords.BackColor =
                Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            // ==========================================
            // SEARCH LABEL AND TEXTBOX
            // ==========================================

            ConfigureLabel(
                this.lblSearch,
                "Search Item or Reference",
                15, 8, 350, 22,
                10, true);

            this.txtSearch.Name = "txtSearch";

            this.txtSearch.Location =
                new Point(15, 34);

            this.txtSearch.Size =
                new Size(350, 30);

            this.txtSearch.Font =
                new Font("Segoe UI", 11);

            this.txtSearch.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtSearch.MaxLength = 120;

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            // ==========================================
            // STATUS FILTER
            // ==========================================

            ConfigureLabel(
                this.lblFilter,
                "Restock Status",
                380, 8, 190, 22,
                10, true);

            this.cmbStatus.Name = "cmbStatus";

            this.cmbStatus.Location =
                new Point(380, 34);

            this.cmbStatus.Size =
                new Size(190, 30);

            this.cmbStatus.Font =
                new Font("Segoe UI", 10);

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
                585, 32, 100, 34);

            this.btnClear.BackColor =
                Color.White;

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
                "Refresh Records",
                700, 32, 180, 34);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ==========================================
            // RESTOCK DATA GRID
            // ==========================================

            this.dgvRestocks.Name =
                "dgvRestocks";

            this.dgvRestocks.Location =
                new Point(15, 80);

            this.dgvRestocks.Size =
                new Size(865, 155);

            this.dgvRestocks.BackgroundColor =
                Color.White;

            this.dgvRestocks.BorderStyle =
                BorderStyle.FixedSingle;

            this.dgvRestocks.ReadOnly = true;

            this.dgvRestocks.AllowUserToAddRows =
                false;

            this.dgvRestocks.AllowUserToDeleteRows =
                false;

            this.dgvRestocks.AllowUserToResizeRows =
                false;

            this.dgvRestocks.RowHeadersVisible =
                false;

            this.dgvRestocks.MultiSelect =
                false;

            this.dgvRestocks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvRestocks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .DisplayedCells;

            this.dgvRestocks.ScrollBars =
                ScrollBars.Both;

            this.dgvRestocks.EnableHeadersVisualStyles =
                false;

            this.dgvRestocks.ColumnHeadersHeight =
                40;

            this.dgvRestocks
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvRestocks
                .ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.dgvRestocks
                .ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvRestocks.RowTemplate.Height =
                35;

            this.dgvRestocks.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvRestocks.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvRestocks
                .DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 220, 226);

            this.dgvRestocks
                .DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvRestocks
                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvRestocks.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;

            this.dgvRestocks.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvRestocks.SelectionChanged +=
                this.dgvRestocks_SelectionChanged;

            this.dgvRestocks.CellFormatting +=
                this.dgvRestocks_CellFormatting;

            // ==========================================
            // RECORD COUNTER
            // ==========================================

            ConfigureLabel(
                this.lblRecordCount,
                "Showing 0 restock requests",
                15, 242, 850, 25,
                9, false);

            this.lblRecordCount.ForeColor =
                Color.Gray;

            this.pnlRecords.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.lblFilter,
                    this.cmbStatus,
                    this.btnClear,
                    this.btnRefresh,
                    this.dgvRestocks,
                    this.lblRecordCount
                });

            // ==========================================
            // SELECTED RESTOCK DETAILS PANEL
            // ==========================================

            this.pnlDetails.Name = "pnlDetails";

            this.pnlDetails.Location =
                new Point(15, 425);

            this.pnlDetails.Size =
                new Size(900, 240);

            this.pnlDetails.BackColor =
                Color.FromArgb(255, 240, 242);

            this.pnlDetails.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblDetailsTitle,
                "Selected Restock Request",
                15, 8, 865, 30,
                14, true);

            this.lblDetailsTitle.ForeColor =
                Color.FromArgb(200, 16, 46);

            // ==========================================
            // REQUISITION REFERENCE
            // ==========================================

            ConfigureLabel(
                this.lblReferenceCaption,
                "Requisition Reference",
                15, 43, 410, 20,
                9, true);

            ConfigureLabel(
                this.lblReferenceValue,
                "-",
                15, 65, 410, 26,
                10, false);

            // ==========================================
            // ITEM NAME
            // ==========================================

            ConfigureLabel(
                this.lblItemCaption,
                "Item Name",
                450, 43, 430, 20,
                9, true);

            ConfigureLabel(
                this.lblItemValue,
                "-",
                450, 65, 430, 26,
                11, true);

            // ==========================================
            // CURRENT STOCK
            // ==========================================

            ConfigureLabel(
                this.lblStockCaption,
                "Current Stock",
                15, 100, 150, 20,
                9, true);

            ConfigureLabel(
                this.lblStockValue,
                "-",
                15, 122, 150, 30,
                15, true);

            // ==========================================
            // QUANTITY NEEDED
            // ==========================================

            ConfigureLabel(
                this.lblNeededCaption,
                "Quantity Needed",
                180, 100, 150, 20,
                9, true);

            ConfigureLabel(
                this.lblNeededValue,
                "-",
                180, 122, 150, 30,
                15, true);

            // ==========================================
            // QUANTITY RECEIVED
            // ==========================================

            ConfigureLabel(
                this.lblReceivedCaption,
                "Quantity Received",
                345, 100, 150, 20,
                9, true);

            ConfigureLabel(
                this.lblReceivedValue,
                "-",
                345, 122, 150, 30,
                15, true);

            // ==========================================
            // REMAINING QUANTITY
            // ==========================================

            ConfigureLabel(
                this.lblRemainingCaption,
                "Remaining Quantity",
                510, 100, 155, 20,
                9, true);

            ConfigureLabel(
                this.lblRemainingValue,
                "-",
                510, 122, 155, 30,
                15, true);

            this.lblRemainingValue.ForeColor =
                Color.FromArgb(200, 16, 46);

            // ==========================================
            // RESTOCK STATUS
            // ==========================================

            ConfigureLabel(
                this.lblStatusCaption,
                "Restock Status",
                680, 100, 200, 20,
                9, true);

            ConfigureLabel(
                this.lblStatusValue,
                "-",
                680, 122, 200, 30,
                11, true);

            // ==========================================
            // TRACKING MESSAGE
            // ==========================================

            ConfigureLabel(
                this.lblTrackingMessage,
                "Select a restock request to view its details.",
                15, 165, 590, 60,
                10, false);

            this.lblTrackingMessage.BackColor =
                Color.White;

            this.lblTrackingMessage.ForeColor =
                Color.FromArgb(80, 80, 80);

            this.lblTrackingMessage.Padding =
                new Padding(10, 5, 10, 5);

            this.lblTrackingMessage.TextAlign =
                ContentAlignment.MiddleLeft;

            this.lblTrackingMessage.AutoEllipsis =
                false;

            // ==========================================
            // SYNCHRONIZE BUTTON
            // ==========================================

            ConfigureButton(
                this.btnSynchronize,
                "Synchronize Status",
                620, 173, 260, 44);

            this.btnSynchronize.Enabled =
                false;

            this.btnSynchronize.Click +=
                this.btnSynchronize_Click;

            this.pnlDetails.Controls.AddRange(
                new Control[]
                {
                    this.lblDetailsTitle,

                    this.lblReferenceCaption,
                    this.lblReferenceValue,

                    this.lblItemCaption,
                    this.lblItemValue,

                    this.lblStockCaption,
                    this.lblStockValue,

                    this.lblNeededCaption,
                    this.lblNeededValue,

                    this.lblReceivedCaption,
                    this.lblReceivedValue,

                    this.lblRemainingCaption,
                    this.lblRemainingValue,

                    this.lblStatusCaption,
                    this.lblStatusValue,

                    this.lblTrackingMessage,
                    this.btnSynchronize
                });

            // ==========================================
            // ADD CONTENT PANELS
            // ==========================================

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.pnlStatistics,
                    this.pnlRecords,
                    this.pnlDetails
                });

            // ==========================================
            // FOOTER PANEL
            // ==========================================

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor =
                Color.White;

            ConfigureLabel(
                this.lblFooter,
                "Restock tracking only. Receiving is handled " +
                "by the Delivery and Inventory modules.",
                15, 10, 750, 45,
                9, false);

            this.lblFooter.ForeColor =
                Color.Gray;

            ConfigureButton(
                this.btnClose,
                "Close",
                820, 12, 125, 42);

            this.btnClose.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.btnClose.Click +=
                this.btnClose_Click;

            this.pnlFooter.Controls.AddRange(
                new Control[]
                {
                    this.lblFooter,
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
                new Size(960, 740);

            this.MinimumSize =
                new Size(960, 600);

            this.Font =
                new Font("Segoe UI", 9);

            this.BackColor =
                Color.White;

            this.FormBorderStyle =
                FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name =
                "FrmRestockTracking";

            this.Text =
                "Solemate Management System - " +
                "Restock Request Tracking";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmRestockTracking_Load;

            this.ResumeLayout(false);
        }

        // ==========================================
        // LABEL CONFIGURATION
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
        // BUTTON CONFIGURATION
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

            button.ForeColor =
                Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderSize =
                0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.UseVisualStyleBackColor =
                false;

            button.Cursor =
                Cursors.Hand;
        }

        // ==========================================
        // STATISTIC CARD CONFIGURATION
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
                new Size(290, 100);

            panel.BackColor =
                Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                caption,
                title,
                15, 10, 260, 25,
                10, true);

            caption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                value,
                "0",
                15, 38, 260, 50,
                26, true);

            value.ForeColor =
                valueColor;

            panel.Controls.AddRange(
                new Control[]
                {
                    caption,
                    value
                });
        }
    }
}
