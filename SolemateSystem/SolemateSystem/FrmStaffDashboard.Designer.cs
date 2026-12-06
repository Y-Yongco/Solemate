using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmStaffDashboard
    {
        private System.ComponentModel.IContainer
            components = null;

        // Main panels
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlStatistics;
        private Panel pnlRecords;

        // Sidebar labels
        private Label lblBrand;
        private Label lblSystem;
        private Label lblUserName;
        private Label lblUserRole;

        // Navigation buttons
        private Button btnDashboard;
        private Button btnNewRequisition;
        private Button btnMyRequests;
        private Button btnInventory;
        private Button btnPurchasing;
        private Button btnDelivery;
        private Button btnNotifications;
        private Button btnLogout;

        // Main content labels
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblTableTitle;
        private Label lblFooter;

        // Statistics panels
        private Panel pnlTotalCard;
        private Panel pnlPendingCard;
        private Panel pnlApprovedCard;
        private Panel pnlRevisionCard;

        // Statistics captions
        private Label lblTotalCaption;
        private Label lblPendingCaption;
        private Label lblApprovedCaption;
        private Label lblRevisionCaption;

        // Statistics values
        private Label lblTotalRequests;
        private Label lblPendingRequests;
        private Label lblApprovedRequests;
        private Label lblRevisionRequests;

        // Data records
        private DataGridView dgvRecords;
        private Button btnRefresh;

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
            this.pnlSidebar = new Panel();
            this.pnlContent = new Panel();
            this.pnlStatistics = new Panel();
            this.pnlRecords = new Panel();

            this.lblBrand = new Label();
            this.lblSystem = new Label();
            this.lblUserName = new Label();
            this.lblUserRole = new Label();

            this.btnDashboard = new Button();
            this.btnNewRequisition = new Button();
            this.btnMyRequests = new Button();
            this.btnInventory = new Button();
            this.btnPurchasing = new Button();
            this.btnDelivery = new Button();
            this.btnNotifications = new Button();
            this.btnLogout = new Button();

            this.lblPageTitle = new Label();
            this.lblPageSubtitle = new Label();
            this.lblTableTitle = new Label();
            this.lblFooter = new Label();

            this.pnlTotalCard = new Panel();
            this.pnlPendingCard = new Panel();
            this.pnlApprovedCard = new Panel();
            this.pnlRevisionCard = new Panel();

            this.lblTotalCaption = new Label();
            this.lblPendingCaption = new Label();
            this.lblApprovedCaption = new Label();
            this.lblRevisionCaption = new Label();

            this.lblTotalRequests = new Label();
            this.lblPendingRequests = new Label();
            this.lblApprovedRequests = new Label();
            this.lblRevisionRequests = new Label();

            this.dgvRecords = new DataGridView();
            this.btnRefresh = new Button();

            this.SuspendLayout();

            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlRecords.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                this.dgvRecords).BeginInit();

            // ==========================================
            // SIDEBAR
            // ==========================================

            this.pnlSidebar.Name = "pnlSidebar";

            this.pnlSidebar.BackColor =
                Color.FromArgb(200, 16, 46);

            this.pnlSidebar.Dock = DockStyle.Left;

            this.pnlSidebar.Width = 240;

            // ==========================================
            // BRAND NAME
            // ==========================================

            this.lblBrand.Name = "lblBrand";

            this.lblBrand.Text = "SOLEMATE";

            this.lblBrand.Location =
                new Point(20, 25);

            this.lblBrand.Size =
                new Size(205, 45);

            this.lblBrand.Font =
                new Font(
                    "Segoe UI",
                    24,
                    FontStyle.Bold);

            this.lblBrand.ForeColor =
                Color.White;

            // ==========================================
            // SYSTEM NAME
            // ==========================================

            this.lblSystem.Name = "lblSystem";

            this.lblSystem.Text =
                "MANAGEMENT SYSTEM";

            this.lblSystem.Location =
                new Point(22, 72);

            this.lblSystem.Size =
                new Size(205, 25);

            this.lblSystem.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            this.lblSystem.ForeColor =
                Color.FromArgb(255, 220, 226);

            // ==========================================
            // STAFF INFORMATION
            // ==========================================

            this.lblUserName.Name = "lblUserName";

            this.lblUserName.Text = "System Staff";

            this.lblUserName.Location =
                new Point(22, 115);

            this.lblUserName.Size =
                new Size(205, 28);

            this.lblUserName.Font =
                new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold);

            this.lblUserName.ForeColor =
                Color.White;

            this.lblUserRole.Name = "lblUserRole";

            this.lblUserRole.Text = "Staff";

            this.lblUserRole.Location =
                new Point(22, 145);

            this.lblUserRole.Size =
                new Size(205, 25);

            this.lblUserRole.Font =
                new Font("Segoe UI", 10);

            this.lblUserRole.ForeColor =
                Color.FromArgb(255, 220, 226);

            // ==========================================
            // DASHBOARD BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnDashboard,
                "btnDashboard",
                "Dashboard",
                190);

            this.btnDashboard.Click +=
                this.btnDashboard_Click;

            // ==========================================
            // NEW REQUISITION BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnNewRequisition,
                "btnNewRequisition",
                "New Requisition",
                238);

            this.btnNewRequisition.Click +=
                this.btnNewRequisition_Click;

            // ==========================================
            // MY REQUISITIONS BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnMyRequests,
                "btnMyRequests",
                "My Requisitions",
                286);

            this.btnMyRequests.Click +=
                this.btnMyRequests_Click;

            // ==========================================
            // INVENTORY BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnInventory,
                "btnInventory",
                "Inventory",
                334);

            this.btnInventory.Click +=
                this.btnInventory_Click;

            // ==========================================
            // PURCHASING BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnPurchasing,
                "btnPurchasing",
                "Purchasing",
                382);

            this.btnPurchasing.Click +=
                this.btnPurchasing_Click;

            // ==========================================
            // DELIVERY BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnDelivery,
                "btnDelivery",
                "Delivery",
                430);

            this.btnDelivery.Click +=
                this.btnDelivery_Click;

            // ==========================================
            // NOTIFICATIONS BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnNotifications,
                "btnNotifications",
                "Notifications",
                478);

            this.btnNotifications.Click +=
                this.btnNotifications_Click;

            // ==========================================
            // LOGOUT BUTTON
            // ==========================================

            ConfigureNavigationButton(
                this.btnLogout,
                "btnLogout",
                "Logout",
                526);

            this.btnLogout.Dock =
                DockStyle.Bottom;

            this.btnLogout.Height = 50;

            this.btnLogout.BackColor =
                Color.FromArgb(163, 13, 37);

            this.btnLogout.ForeColor =
                Color.White;

            this.btnLogout.TextAlign =
                ContentAlignment.MiddleCenter;

            this.btnLogout.Padding =
                new Padding(0);

            this.btnLogout.FlatAppearance.BorderSize =
                1;

            this.btnLogout.FlatAppearance.BorderColor =
                Color.White;

            this.btnLogout.Click +=
                this.btnLogout_Click;

            // ==========================================
            // ADD SIDEBAR CONTROLS
            // ==========================================

            this.pnlSidebar.Controls.AddRange(
                new Control[]
                {
                    this.lblBrand,
                    this.lblSystem,
                    this.lblUserName,
                    this.lblUserRole,
                    this.btnDashboard,
                    this.btnNewRequisition,
                    this.btnMyRequests,
                    this.btnInventory,
                    this.btnPurchasing,
                    this.btnDelivery,
                    this.btnNotifications,
                    this.btnLogout
                });

            // ==========================================
            // MAIN CONTENT PANEL
            // ==========================================

            this.pnlContent.Name = "pnlContent";

            this.pnlContent.Dock =
                DockStyle.Fill;

            this.pnlContent.BackColor =
                Color.FromArgb(245, 245, 245);

            this.pnlContent.AutoScroll = true;

            this.pnlContent.AutoScrollMinSize =
                new Size(800, 530);

            // ==========================================
            // PAGE TITLE
            // ==========================================

            this.lblPageTitle.Name = "lblPageTitle";

            this.lblPageTitle.Text = "Dashboard";

            this.lblPageTitle.Location =
                new Point(25, 20);

            this.lblPageTitle.Size =
                new Size(740, 45);

            this.lblPageTitle.Font =
                new Font(
                    "Segoe UI",
                    25,
                    FontStyle.Bold);

            this.lblPageTitle.ForeColor =
                Color.FromArgb(37, 37, 37);

            // ==========================================
            // PAGE SUBTITLE
            // ==========================================

            this.lblPageSubtitle.Name =
                "lblPageSubtitle";

            this.lblPageSubtitle.Text =
                "Welcome back, System Staff!";

            this.lblPageSubtitle.Location =
                new Point(28, 70);

            this.lblPageSubtitle.Size =
                new Size(740, 30);

            this.lblPageSubtitle.Font =
                new Font("Segoe UI", 11);

            this.lblPageSubtitle.ForeColor =
                Color.Gray;

            // ==========================================
            // STATISTICS CONTAINER
            // ==========================================

            this.pnlStatistics.Name =
                "pnlStatistics";

            this.pnlStatistics.Location =
                new Point(25, 115);

            this.pnlStatistics.Size =
                new Size(750, 110);

            this.pnlStatistics.BackColor =
                Color.FromArgb(245, 245, 245);

            // My requisitions card

            ConfigureStatisticCard(
                this.pnlTotalCard,
                this.lblTotalCaption,
                this.lblTotalRequests,
                "My Requisitions",
                0);

            // Pending approval card

            ConfigureStatisticCard(
                this.pnlPendingCard,
                this.lblPendingCaption,
                this.lblPendingRequests,
                "Pending Approval",
                190);

            // Approved requests card

            ConfigureStatisticCard(
                this.pnlApprovedCard,
                this.lblApprovedCaption,
                this.lblApprovedRequests,
                "Approved Requests",
                380);

            // For revision card

            ConfigureStatisticCard(
                this.pnlRevisionCard,
                this.lblRevisionCaption,
                this.lblRevisionRequests,
                "For Revision",
                570);

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotalCard,
                    this.pnlPendingCard,
                    this.pnlApprovedCard,
                    this.pnlRevisionCard
                });

            // ==========================================
            // RECORDS PANEL
            // ==========================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(25, 245);

            this.pnlRecords.Size =
                new Size(750, 330);

            this.pnlRecords.BackColor =
                Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlRecords.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right |
                AnchorStyles.Bottom;

            // ==========================================
            // TABLE TITLE
            // ==========================================

            this.lblTableTitle.Name =
                "lblTableTitle";

            this.lblTableTitle.Text =
                "My Recent Requisitions";

            this.lblTableTitle.Location =
                new Point(18, 15);

            this.lblTableTitle.Size =
                new Size(500, 35);

            this.lblTableTitle.Font =
                new Font(
                    "Segoe UI",
                    14,
                    FontStyle.Bold);

            this.lblTableTitle.ForeColor =
                Color.FromArgb(37, 37, 37);

            // ==========================================
            // REFRESH BUTTON
            // ==========================================

            this.btnRefresh.Name = "btnRefresh";

            this.btnRefresh.Text = "Refresh";

            this.btnRefresh.Location =
                new Point(615, 12);

            this.btnRefresh.Size =
                new Size(115, 36);

            this.btnRefresh.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.btnRefresh.BackColor =
                Color.FromArgb(200, 16, 46);

            this.btnRefresh.ForeColor =
                Color.White;

            this.btnRefresh.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.btnRefresh.FlatStyle =
                FlatStyle.Flat;

            this.btnRefresh.FlatAppearance.BorderSize =
                0;

            this.btnRefresh.Cursor =
                Cursors.Hand;

            this.btnRefresh.UseVisualStyleBackColor =
                false;

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ==========================================
            // DATAGRIDVIEW
            // ==========================================

            this.dgvRecords.Name = "dgvRecords";

            this.dgvRecords.Location =
                new Point(18, 65);

            this.dgvRecords.Size =
                new Size(712, 245);

            this.dgvRecords.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.dgvRecords.BackgroundColor =
                Color.White;

            this.dgvRecords.BorderStyle =
                BorderStyle.None;

            this.dgvRecords.ReadOnly = true;

            this.dgvRecords.AllowUserToAddRows =
                false;

            this.dgvRecords.AllowUserToDeleteRows =
                false;

            this.dgvRecords.AllowUserToResizeRows =
                false;

            this.dgvRecords.MultiSelect =
                false;

            this.dgvRecords.RowHeadersVisible =
                false;

            this.dgvRecords.SelectionMode =
                DataGridViewSelectionMode
                .FullRowSelect;

            this.dgvRecords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .DisplayedCells;

            this.dgvRecords.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            this.dgvRecords.ScrollBars =
                ScrollBars.Both;

            this.dgvRecords.EnableHeadersVisualStyles =
                false;

            this.dgvRecords.ColumnHeadersHeight =
                42;

            this.dgvRecords.RowTemplate.Height =
                38;

            this.dgvRecords.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvRecords.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .ForeColor =
                Color.White;

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            this.dgvRecords.DefaultCellStyle.BackColor =
                Color.White;

            this.dgvRecords.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvRecords.DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(255, 240, 242);

            this.dgvRecords.DefaultCellStyle
                .SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvRecords.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            this.dgvRecords.AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvRecords.CellFormatting +=
                this.dgvRecords_CellFormatting;

            this.pnlRecords.Controls.Add(
                this.lblTableTitle);

            this.pnlRecords.Controls.Add(
                this.btnRefresh);

            this.pnlRecords.Controls.Add(
                this.dgvRecords);

            // ==========================================
            // FOOTER
            // ==========================================

            this.lblFooter.Name = "lblFooter";

            this.lblFooter.Text =
                "Solemate Management System | Staff Portal";

            this.lblFooter.Location =
                new Point(25, 595);

            this.lblFooter.Size =
                new Size(750, 25);

            this.lblFooter.Font =
                new Font("Segoe UI", 9);

            this.lblFooter.ForeColor =
                Color.Gray;

            this.lblFooter.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            // ==========================================
            // ADD CONTENT CONTROLS
            // ==========================================

            this.pnlContent.Controls.AddRange(
                new Control[]
                {
                    this.lblPageTitle,
                    this.lblPageSubtitle,
                    this.pnlStatistics,
                    this.pnlRecords,
                    this.lblFooter
                });

            // ==========================================
            // MAIN FORM SETTINGS
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(1040, 630);

            this.MinimumSize =
                new Size(900, 600);

            this.BackColor =
                Color.White;

            this.Font =
                new Font("Segoe UI", 9);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.Name = "FrmStaffDashboard";

            this.Text =
                "Solemate Management System - " +
                "Staff Dashboard";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);

            this.Load +=
                this.FrmStaffDashboard_Load;

            ((System.ComponentModel.ISupportInitialize)
                this.dgvRecords).EndInit();

            this.pnlRecords.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        // ==========================================
        // NAVIGATION BUTTON DESIGN
        // ==========================================

        private void ConfigureNavigationButton(
            Button button,
            string name,
            string text,
            int y)
        {
            button.Name = name;

            button.Text = text;

            button.Location =
                new Point(12, y);

            button.Size =
                new Size(216, 44);

            button.BackColor =
                Color.FromArgb(200, 16, 46);

            button.ForeColor =
                Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderSize =
                0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(163, 13, 37);

            button.TextAlign =
                ContentAlignment.MiddleLeft;

            button.Padding =
                new Padding(12, 0, 0, 0);

            button.Cursor =
                Cursors.Hand;

            button.UseVisualStyleBackColor =
                false;
        }

        // ==========================================
        // STATISTIC CARD DESIGN
        // ==========================================

        private void ConfigureStatisticCard(
            Panel panel,
            Label caption,
            Label value,
            string title,
            int x)
        {
            panel.Location =
                new Point(x, 0);

            panel.Size =
                new Size(180, 110);

            panel.BackColor =
                Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            caption.Text = title;

            caption.Location =
                new Point(12, 12);

            caption.Size =
                new Size(155, 30);

            caption.Font =
                new Font("Segoe UI", 10);

            caption.ForeColor =
                Color.Gray;

            value.Text = "0";

            value.Location =
                new Point(12, 42);

            value.Size =
                new Size(155, 55);

            value.Font =
                new Font(
                    "Segoe UI",
                    30,
                    FontStyle.Bold);

            value.ForeColor =
                Color.FromArgb(200, 16, 46);

            panel.Controls.Add(caption);
            panel.Controls.Add(value);
        }
    }
}