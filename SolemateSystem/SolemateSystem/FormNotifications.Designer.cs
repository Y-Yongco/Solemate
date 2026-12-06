using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmNotifications
    {
        private System.ComponentModel.IContainer
            components = null;

        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlSummary;
        private Panel pnlRecords;
        private Panel pnlDetails;
        private Panel pnlFooter;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblAccount;

        private Label lblTotalCaption;
        private Label lblTotalValue;

        private Label lblSearch;
        private Label lblRecordCount;

        private Label lblDetailsTitle;
        private Label lblDateCaption;
        private Label lblDateValue;

        private Label lblFooter;

        private TextBox txtSearch;
        private TextBox txtMessage;

        private Button btnClear;
        private Button btnRefresh;
        private Button btnClose;

        private DataGridView dgvNotifications;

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
            this.pnlSummary = new Panel();
            this.pnlRecords = new Panel();
            this.pnlDetails = new Panel();
            this.pnlFooter = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblAccount = new Label();

            this.lblTotalCaption = new Label();
            this.lblTotalValue = new Label();

            this.lblSearch = new Label();
            this.lblRecordCount = new Label();

            this.lblDetailsTitle = new Label();
            this.lblDateCaption = new Label();
            this.lblDateValue = new Label();

            this.lblFooter = new Label();

            this.txtSearch = new TextBox();
            this.txtMessage = new TextBox();

            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.btnClose = new Button();

            this.dgvNotifications =
                new DataGridView();

            this.SuspendLayout();

            // ======================================
            // HEADER
            // ======================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 95;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "Notifications",
                20, 8, 760, 45,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "Stay informed about your requisition activities.",
                23, 55, 760, 25,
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
                new Size(820, 615);

            // ======================================
            // SUMMARY PANEL
            // ======================================

            this.pnlSummary.Name = "pnlSummary";

            this.pnlSummary.Location =
                new Point(15, 15);

            this.pnlSummary.Size =
                new Size(790, 90);

            this.pnlSummary.BackColor = Color.White;

            this.pnlSummary.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblTotalCaption,
                "Total Notifications",
                15, 8, 300, 25,
                10, true);

            this.lblTotalCaption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblTotalValue,
                "0",
                15, 32, 300, 48,
                26, true);

            this.lblTotalValue.ForeColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblAccount,
                "Logged in as:",
                330, 20, 440, 50,
                10, true);

            this.lblAccount.TextAlign =
                ContentAlignment.MiddleRight;

            this.pnlSummary.Controls.AddRange(
                new Control[]
                {
                    this.lblTotalCaption,
                    this.lblTotalValue,
                    this.lblAccount
                });

            // ======================================
            // RECORDS PANEL
            // ======================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(15, 120);

            this.pnlRecords.Size =
                new Size(790, 290);

            this.pnlRecords.BackColor = Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblSearch,
                "Search Notifications",
                15, 8, 430, 25,
                10, true);

            // Search textbox

            this.txtSearch.Name = "txtSearch";

            this.txtSearch.Location =
                new Point(15, 36);

            this.txtSearch.Size =
                new Size(460, 30);

            this.txtSearch.Font =
                new Font("Segoe UI", 11);

            this.txtSearch.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtSearch.MaxLength = 150;

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            // Clear button

            ConfigureButton(
                this.btnClear,
                "Clear",
                490, 33, 100, 34);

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

            // Refresh button

            ConfigureButton(
                this.btnRefresh,
                "Refresh",
                605, 33, 165, 34);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ======================================
            // NOTIFICATIONS DATA GRID
            // ======================================

            this.dgvNotifications.Name =
                "dgvNotifications";

            this.dgvNotifications.Location =
                new Point(15, 80);

            this.dgvNotifications.Size =
                new Size(755, 165);

            this.dgvNotifications.BackgroundColor =
                Color.White;

            this.dgvNotifications.BorderStyle =
                BorderStyle.FixedSingle;

            this.dgvNotifications.ReadOnly = true;

            this.dgvNotifications.AllowUserToAddRows =
                false;

            this.dgvNotifications.AllowUserToDeleteRows =
                false;

            this.dgvNotifications.AllowUserToResizeRows =
                false;

            this.dgvNotifications.RowHeadersVisible =
                false;

            this.dgvNotifications.MultiSelect = false;

            this.dgvNotifications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvNotifications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvNotifications.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.DisplayedCells;

            this.dgvNotifications.ScrollBars =
                ScrollBars.Both;

            this.dgvNotifications.EnableHeadersVisualStyles =
                false;

            this.dgvNotifications.ColumnHeadersHeight =
                40;

            this.dgvNotifications
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvNotifications
                .ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.dgvNotifications
                .ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvNotifications.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvNotifications.DefaultCellStyle.Padding =
                new Padding(4);

            this.dgvNotifications.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvNotifications
                .DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 220, 226);

            this.dgvNotifications
                .DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvNotifications
                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvNotifications.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvNotifications.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvNotifications.SelectionChanged +=
                this.dgvNotifications_SelectionChanged;

            ConfigureLabel(
                this.lblRecordCount,
                "Showing 0 notifications",
                15, 252, 755, 25,
                9, false);

            this.lblRecordCount.ForeColor = Color.Gray;

            this.pnlRecords.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.btnClear,
                    this.btnRefresh,
                    this.dgvNotifications,
                    this.lblRecordCount
                });

            // ======================================
            // NOTIFICATION DETAILS
            // ======================================

            this.pnlDetails.Name = "pnlDetails";

            this.pnlDetails.Location =
                new Point(15, 425);

            this.pnlDetails.Size =
                new Size(790, 175);

            this.pnlDetails.BackColor =
                Color.FromArgb(255, 240, 242);

            this.pnlDetails.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblDetailsTitle,
                "Notification Details",
                15, 8, 755, 30,
                14, true);

            this.lblDetailsTitle.ForeColor =
                Color.FromArgb(200, 16, 46);

            // Full message textbox

            this.txtMessage.Name = "txtMessage";

            this.txtMessage.Location =
                new Point(15, 45);

            this.txtMessage.Size =
                new Size(755, 80);

            this.txtMessage.Multiline = true;

            this.txtMessage.ReadOnly = true;

            this.txtMessage.WordWrap = true;

            this.txtMessage.ScrollBars =
                ScrollBars.Vertical;

            this.txtMessage.BackColor = Color.White;

            this.txtMessage.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.txtMessage.Font =
                new Font("Segoe UI", 10);

            this.txtMessage.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblDateCaption,
                "Date received:",
                15, 135, 120, 25,
                9, true);

            ConfigureLabel(
                this.lblDateValue,
                "-",
                140, 135, 630, 25,
                9, false);

            this.pnlDetails.Controls.AddRange(
                new Control[]
                {
                    this.lblDetailsTitle,
                    this.txtMessage,
                    this.lblDateCaption,
                    this.lblDateValue
                });

            // Add all content panels

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.pnlSummary,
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
                "Notifications are automatically recorded by the system.",
                15, 10, 620, 45,
                9, false);

            this.lblFooter.ForeColor = Color.Gray;

            ConfigureButton(
                this.btnClose,
                "Close",
                700, 12, 125, 42);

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
                new Size(840, 760);

            this.MinimumSize =
                new Size(840, 600);

            this.Font =
                new Font("Segoe UI", 9);

            this.BackColor = Color.White;

            this.FormBorderStyle =
                FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmNotifications";

            this.Text =
                "Solemate Management System - Notifications";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmNotifications_Load;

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
    }
}
