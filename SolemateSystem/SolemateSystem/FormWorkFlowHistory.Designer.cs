using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmWorkflowHistory
    {
        private System.ComponentModel.IContainer
            components = null;

        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlStatistics;
        private Panel pnlTotal;
        private Panel pnlToday;
        private Panel pnlRecords;
        private Panel pnlDetails;
        private Panel pnlFooter;

        private Label lblTitle;
        private Label lblSubtitle;

        private Label lblTotalCaption;
        private Label lblTotalValue;

        private Label lblTodayCaption;
        private Label lblTodayValue;

        private Label lblSearch;
        private Label lblFilter;
        private Label lblRecordCount;

        private Label lblDetailsTitle;
        private Label lblLogIdCaption;
        private Label lblLogIdValue;
        private Label lblDateCaption;
        private Label lblDateValue;

        private Label lblFooter;

        private TextBox txtSearch;
        private TextBox txtDescription;

        private ComboBox cmbDateFilter;

        private Button btnClear;
        private Button btnRefresh;
        private Button btnClose;

        private DataGridView dgvHistory;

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

            this.pnlTotal = new Panel();
            this.pnlToday = new Panel();

            this.pnlRecords = new Panel();
            this.pnlDetails = new Panel();
            this.pnlFooter = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblTotalCaption = new Label();
            this.lblTotalValue = new Label();

            this.lblTodayCaption = new Label();
            this.lblTodayValue = new Label();

            this.lblSearch = new Label();
            this.lblFilter = new Label();
            this.lblRecordCount = new Label();

            this.lblDetailsTitle = new Label();
            this.lblLogIdCaption = new Label();
            this.lblLogIdValue = new Label();
            this.lblDateCaption = new Label();
            this.lblDateValue = new Label();

            this.lblFooter = new Label();

            this.txtSearch = new TextBox();
            this.txtDescription = new TextBox();

            this.cmbDateFilter = new ComboBox();

            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.btnClose = new Button();

            this.dgvHistory = new DataGridView();

            this.SuspendLayout();

            // ======================================
            // HEADER PANEL
            // ======================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 95;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "Workflow History",
                20, 8, 850, 45,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "Monitor recorded system activities and requisition transactions.",
                23, 55, 850, 25,
                10, false);

            this.lblSubtitle.ForeColor = Color.White;

            this.pnlHeader.Controls.AddRange(
                new Control[]
                {
                    this.lblTitle,
                    this.lblSubtitle
                });

            // ======================================
            // SCROLLABLE CONTENT
            // ======================================

            this.pnlContent.Name = "pnlContent";

            this.pnlContent.Dock = DockStyle.Fill;

            this.pnlContent.BackColor =
                Color.FromArgb(245, 245, 245);

            this.pnlContent.AutoScroll = true;

            this.pnlContent.AutoScrollMinSize =
                new Size(920, 650);

            // ======================================
            // STATISTICS PANEL
            // ======================================

            this.pnlStatistics.Name =
                "pnlStatistics";

            this.pnlStatistics.Location =
                new Point(15, 15);

            this.pnlStatistics.Size =
                new Size(890, 100);

            ConfigureCard(
                this.pnlTotal,
                this.lblTotalCaption,
                this.lblTotalValue,
                "Total Recorded Activities",
                0,
                Color.FromArgb(200, 16, 46));

            ConfigureCard(
                this.pnlToday,
                this.lblTodayCaption,
                this.lblTodayValue,
                "Today's Activities",
                450,
                Color.FromArgb(37, 37, 37));

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotal,
                    this.pnlToday
                });

            // ======================================
            // RECORDS PANEL
            // ======================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(15, 130);

            this.pnlRecords.Size =
                new Size(890, 300);

            this.pnlRecords.BackColor = Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblSearch,
                "Search Activity or Reference",
                15, 8, 390, 25,
                10, true);

            this.txtSearch.Name = "txtSearch";

            this.txtSearch.Location =
                new Point(15, 36);

            this.txtSearch.Size =
                new Size(390, 30);

            this.txtSearch.Font =
                new Font("Segoe UI", 11);

            this.txtSearch.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtSearch.MaxLength = 150;

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            // ======================================
            // DATE FILTER
            // ======================================

            ConfigureLabel(
                this.lblFilter,
                "Date Filter",
                420, 8, 180, 25,
                10, true);

            this.cmbDateFilter.Name =
                "cmbDateFilter";

            this.cmbDateFilter.Location =
                new Point(420, 36);

            this.cmbDateFilter.Size =
                new Size(180, 30);

            this.cmbDateFilter.Font =
                new Font("Segoe UI", 10);

            this.cmbDateFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbDateFilter.SelectedIndexChanged +=
                this.cmbDateFilter_SelectedIndexChanged;

            // ======================================
            // CLEAR BUTTON
            // ======================================

            ConfigureButton(
                this.btnClear,
                "Clear",
                615, 33, 100, 34);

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

            // ======================================
            // REFRESH BUTTON
            // ======================================

            ConfigureButton(
                this.btnRefresh,
                "Refresh",
                730, 33, 140, 34);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ======================================
            // WORKFLOW HISTORY GRID
            // ======================================

            this.dgvHistory.Name = "dgvHistory";

            this.dgvHistory.Location =
                new Point(15, 80);

            this.dgvHistory.Size =
                new Size(855, 175);

            this.dgvHistory.BackgroundColor =
                Color.White;

            this.dgvHistory.BorderStyle =
                BorderStyle.FixedSingle;

            this.dgvHistory.ReadOnly = true;

            this.dgvHistory.AllowUserToAddRows =
                false;

            this.dgvHistory.AllowUserToDeleteRows =
                false;

            this.dgvHistory.AllowUserToResizeRows =
                false;

            this.dgvHistory.RowHeadersVisible =
                false;

            this.dgvHistory.MultiSelect = false;

            this.dgvHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvHistory.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.DisplayedCells;

            this.dgvHistory.ScrollBars =
                ScrollBars.Both;

            this.dgvHistory.EnableHeadersVisualStyles =
                false;

            this.dgvHistory.ColumnHeadersHeight = 40;

            this.dgvHistory
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvHistory
                .ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.dgvHistory
                .ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvHistory.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvHistory.DefaultCellStyle.Padding =
                new Padding(4);

            this.dgvHistory.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvHistory
                .DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 220, 226);

            this.dgvHistory
                .DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvHistory
                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvHistory.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvHistory.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvHistory.SelectionChanged +=
                this.dgvHistory_SelectionChanged;

            ConfigureLabel(
                this.lblRecordCount,
                "Showing 0 activities",
                15, 262, 855, 25,
                9, false);

            this.lblRecordCount.ForeColor = Color.Gray;

            this.pnlRecords.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.lblFilter,
                    this.cmbDateFilter,
                    this.btnClear,
                    this.btnRefresh,
                    this.dgvHistory,
                    this.lblRecordCount
                });

            // ======================================
            // SELECTED ACTIVITY DETAILS
            // ======================================

            this.pnlDetails.Name = "pnlDetails";

            this.pnlDetails.Location =
                new Point(15, 445);

            this.pnlDetails.Size =
                new Size(890, 190);

            this.pnlDetails.BackColor =
                Color.FromArgb(255, 240, 242);

            this.pnlDetails.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblDetailsTitle,
                "Selected Activity",
                15, 8, 855, 30,
                14, true);

            this.lblDetailsTitle.ForeColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblLogIdCaption,
                "Log ID:",
                15, 45, 65, 25,
                10, true);

            ConfigureLabel(
                this.lblLogIdValue,
                "-",
                85, 45, 180, 25,
                10, false);

            ConfigureLabel(
                this.lblDateCaption,
                "Date and Time:",
                300, 45, 125, 25,
                10, true);

            ConfigureLabel(
                this.lblDateValue,
                "-",
                430, 45, 440, 25,
                10, false);

            // Full activity description

            this.txtDescription.Name =
                "txtDescription";

            this.txtDescription.Location =
                new Point(15, 80);

            this.txtDescription.Size =
                new Size(855, 95);

            this.txtDescription.Multiline = true;

            this.txtDescription.ReadOnly = true;

            this.txtDescription.WordWrap = true;

            this.txtDescription.ScrollBars =
                ScrollBars.Vertical;

            this.txtDescription.BackColor = Color.White;

            this.txtDescription.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.txtDescription.Font =
                new Font("Segoe UI", 10);

            this.txtDescription.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlDetails.Controls.AddRange(
                new Control[]
                {
                    this.lblDetailsTitle,
                    this.lblLogIdCaption,
                    this.lblLogIdValue,
                    this.lblDateCaption,
                    this.lblDateValue,
                    this.txtDescription
                });

            // Add all content panels

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.pnlStatistics,
                    this.pnlRecords,
                    this.pnlDetails
                });

            // ======================================
            // FOOTER
            // ======================================

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor = Color.White;

            ConfigureLabel(
                this.lblFooter,
                "Administrator access only. Workflow records are read-only.",
                15, 10, 720, 45,
                9, false);

            this.lblFooter.ForeColor = Color.Gray;

            ConfigureButton(
                this.btnClose,
                "Close",
                800, 12, 125, 42);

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

            // ======================================
            // MAIN FORM
            // ======================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(940, 800);

            this.MinimumSize =
                new Size(940, 600);

            this.Font =
                new Font("Segoe UI", 9);

            this.BackColor = Color.White;

            this.FormBorderStyle =
                FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmWorkflowHistory";

            this.Text =
                "Solemate Management System - Workflow History";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmWorkflowHistory_Load;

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
        // STATISTICS CARD CONFIGURATION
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
                new Size(440, 100);

            panel.BackColor = Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                caption,
                title,
                15, 10, 410, 25,
                10, true);

            caption.ForeColor = Color.Gray;

            ConfigureLabel(
                value,
                "0",
                15, 38, 410, 50,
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
