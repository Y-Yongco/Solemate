using System.Drawing;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmAdminDashboard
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
        private Button btnUsers;
        private Button btnRequisitions;
        private Button btnInventory;
        private Button btnPurchasing;
        private Button btnDelivery;
        private Button btnRestocks;
        private Button btnNotifications;
        private Button btnHistory;
        private Button btnLogout;

        // Page labels
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblTableTitle;
        private Label lblFooter;

        // Statistic cards
        private Panel pnlTotalCard;
        private Panel pnlPendingCard;
        private Panel pnlInventoryCard;
        private Panel pnlRestockCard;

        private Label lblTotalCaption;
        private Label lblPendingCaption;
        private Label lblInventoryCaption;
        private Label lblRestockCaption;

        private Label lblTotalRequests;
        private Label lblPendingRequests;
        private Label lblInventoryItems;
        private Label lblPendingRestocks;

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
            this.btnUsers = new Button();
            this.btnRequisitions = new Button();
            this.btnInventory = new Button();
            this.btnPurchasing = new Button();
            this.btnDelivery = new Button();
            this.btnRestocks = new Button();
            this.btnNotifications = new Button();
            this.btnHistory = new Button();
            this.btnLogout = new Button();

            this.lblPageTitle = new Label();
            this.lblPageSubtitle = new Label();
            this.lblTableTitle = new Label();
            this.lblFooter = new Label();

            this.pnlTotalCard = new Panel();
            this.pnlPendingCard = new Panel();
            this.pnlInventoryCard = new Panel();
            this.pnlRestockCard = new Panel();

            this.lblTotalCaption = new Label();
            this.lblPendingCaption = new Label();
            this.lblInventoryCaption = new Label();
            this.lblRestockCaption = new Label();

            this.lblTotalRequests = new Label();
            this.lblPendingRequests = new Label();
            this.lblInventoryItems = new Label();
            this.lblPendingRestocks = new Label();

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

            // Brand

            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "SOLEMATE";

            this.lblBrand.Location =
                new Point(20, 25);

            this.lblBrand.Size =
                new Size(205, 45);

            this.lblBrand.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            this.lblBrand.ForeColor = Color.White;

            // System name

            this.lblSystem.Name = "lblSystem";

            this.lblSystem.Text =
                "MANAGEMENT SYSTEM";

            this.lblSystem.Location =
                new Point(22, 72);

            this.lblSystem.Size =
                new Size(205, 25);

            this.lblSystem.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            this.lblSystem.ForeColor =
                Color.FromArgb(255, 220, 226);

            // Current user

            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Text = "Administrator";

            this.lblUserName.Location =
                new Point(22, 115);

            this.lblUserName.Size =
                new Size(205, 28);

            this.lblUserName.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            this.lblUserName.ForeColor = Color.White;

            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Text = "Admin";

            this.lblUserRole.Location =
                new Point(22, 145);

            this.lblUserRole.Size =
                new Size(205, 25);

            this.lblUserRole.Font =
                new Font("Segoe UI", 10);

            this.lblUserRole.ForeColor =
                Color.FromArgb(255, 220, 226);

            // ==========================================
            // SIDEBAR NAVIGATION
            // ==========================================

            ConfigureNavigationButton(
                this.btnDashboard,
                "btnDashboard",
                "Dashboard",
                190);

            this.btnDashboard.Click +=
                this.btnDashboard_Click;

            ConfigureNavigationButton(
                this.btnUsers,
                "btnUsers",
                "User Management",
                235);

            this.btnUsers.Click +=
                this.btnUsers_Click;

            ConfigureNavigationButton(
                this.btnRequisitions,
                "btnRequisitions",
                "Requisitions",
                280);

            this.btnRequisitions.Click +=
                this.btnRequisitions_Click;

            ConfigureNavigationButton(
                this.btnInventory,
                "btnInventory",
                "Inventory",
                325);

            this.btnInventory.Click +=
                this.btnInventory_Click;

            ConfigureNavigationButton(
                this.btnPurchasing,
                "btnPurchasing",
                "Purchasing",
                370);

            this.btnPurchasing.Click +=
                this.btnPurchasing_Click;

            ConfigureNavigationButton(
                this.btnDelivery,
                "btnDelivery",
                "Delivery",
                415);

            this.btnDelivery.Click +=
                this.btnDelivery_Click;

            ConfigureNavigationButton(
                this.btnRestocks,
                "btnRestocks",
                "Restock Management",
                460);

            this.btnRestocks.Click +=
                this.btnRestocks_Click;

            ConfigureNavigationButton(
                this.btnNotifications,
                "btnNotifications",
                "Notifications",
                505);

            this.btnNotifications.Click +=
                this.btnNotifications_Click;

            ConfigureNavigationButton(
                this.btnHistory,
                "btnHistory",
                "Workflow History",
                550);

            this.btnHistory.Click +=
                this.btnHistory_Click;

            ConfigureNavigationButton(
    this.btnLogout,
    "btnLogout",
    "Logout",
    600);

            this.btnLogout.Dock = DockStyle.Bottom;

            this.btnLogout.Height = 50;

            this.btnLogout.BackColor =
                Color.FromArgb(163, 13, 37);

            this.btnLogout.ForeColor = Color.White;

            this.btnLogout.TextAlign =
                ContentAlignment.MiddleCenter;

            this.btnLogout.Padding = new Padding(0);

            this.btnLogout.FlatAppearance.BorderSize = 1;

            this.btnLogout.FlatAppearance.BorderColor =
                Color.White;

            this.btnLogout.Click +=
                this.btnLogout_Click;

            // Add sidebar controls

            this.pnlSidebar.Controls.AddRange(
                new Control[]
                {
                    this.lblBrand,
                    this.lblSystem,
                    this.lblUserName,
                    this.lblUserRole,
                    this.btnDashboard,
                    this.btnUsers,
                    this.btnRequisitions,
                    this.btnInventory,
                    this.btnPurchasing,
                    this.btnDelivery,
                    this.btnRestocks,
                    this.btnNotifications,
                    this.btnHistory,
                    this.btnLogout
                });

            // ==========================================
            // MAIN CONTENT
            // ==========================================

            this.pnlContent.Name = "pnlContent";

            this.pnlContent.Dock = DockStyle.Fill;

            this.pnlContent.BackColor =
                Color.FromArgb(245, 245, 245);

            // Page title

            this.lblPageTitle.Name = "lblPageTitle";

            this.lblPageTitle.Text = "Dashboard";

            this.lblPageTitle.Location =
                new Point(25, 20);

            this.lblPageTitle.Size =
                new Size(900, 45);

            this.lblPageTitle.Font =
                new Font("Segoe UI", 25, FontStyle.Bold);

            this.lblPageTitle.ForeColor =
                Color.FromArgb(37, 37, 37);

            // Page subtitle

            this.lblPageSubtitle.Name =
                "lblPageSubtitle";

            this.lblPageSubtitle.Text =
                "Welcome back, Administrator!";

            this.lblPageSubtitle.Location =
                new Point(28, 70);

            this.lblPageSubtitle.Size =
                new Size(900, 30);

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
                new Size(910, 110);

            this.pnlStatistics.BackColor =
                Color.FromArgb(245, 245, 245);

            // Total requisitions card

            ConfigureStatisticCard(
                this.pnlTotalCard,
                this.lblTotalCaption,
                this.lblTotalRequests,
                "Total Requisitions",
                0);

            // Pending approval card

            ConfigureStatisticCard(
                this.pnlPendingCard,
                this.lblPendingCaption,
                this.lblPendingRequests,
                "Pending Approval",
                230);

            // Inventory card

            ConfigureStatisticCard(
                this.pnlInventoryCard,
                this.lblInventoryCaption,
                this.lblInventoryItems,
                "Inventory Items",
                460);

            // Restock card

            ConfigureStatisticCard(
                this.pnlRestockCard,
                this.lblRestockCaption,
                this.lblPendingRestocks,
                "Pending Restocks",
                690);

            this.pnlStatistics.Controls.AddRange(
                new Control[]
                {
                    this.pnlTotalCard,
                    this.pnlPendingCard,
                    this.pnlInventoryCard,
                    this.pnlRestockCard
                });

            // ==========================================
            // RECORDS PANEL
            // ==========================================

            this.pnlRecords.Name = "pnlRecords";

            this.pnlRecords.Location =
                new Point(25, 245);

            this.pnlRecords.Size =
                new Size(910, 455);

            this.pnlRecords.BackColor = Color.White;

            this.pnlRecords.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlRecords.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // Table title

            this.lblTableTitle.Name =
                "lblTableTitle";

            this.lblTableTitle.Text =
                "Recent Requisitions";

            this.lblTableTitle.Location =
                new Point(18, 15);

            this.lblTableTitle.Size =
                new Size(650, 35);

            this.lblTableTitle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            this.lblTableTitle.ForeColor =
                Color.FromArgb(37, 37, 37);

            // ==========================================
            // REFRESH BUTTON
            // ==========================================

            this.btnRefresh.Name = "btnRefresh";

            this.btnRefresh.Text = "Refresh";

            this.btnRefresh.Location =
                new Point(775, 12);

            this.btnRefresh.Size =
                new Size(115, 36);

            this.btnRefresh.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.btnRefresh.BackColor =
                Color.FromArgb(200, 16, 46);

            this.btnRefresh.ForeColor = Color.White;

            this.btnRefresh.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            this.btnRefresh.FlatStyle =
                FlatStyle.Flat;

            this.btnRefresh.FlatAppearance.BorderSize = 0;

            this.btnRefresh.Cursor = Cursors.Hand;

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
                new Size(872, 370);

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

            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AllowUserToResizeRows = false;

            this.dgvRecords.MultiSelect = false;

            this.dgvRecords.RowHeadersVisible = false;

            this.dgvRecords.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvRecords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .DisplayedCells;

            this.dgvRecords.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            this.dgvRecords.EnableHeadersVisualStyles =
                false;

            this.dgvRecords.ColumnHeadersHeight = 42;

            this.dgvRecords.RowTemplate.Height = 38;

            this.dgvRecords.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvRecords.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvRecords.ColumnHeadersDefaultCellStyle
                .Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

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
                "Solemate Management System | " +
                "Administration Portal";

            this.lblFooter.Location =
                new Point(25, 715);

            this.lblFooter.Size =
                new Size(910, 25);

            this.lblFooter.Font =
                new Font("Segoe UI", 9);

            this.lblFooter.ForeColor =
                Color.Gray;

            this.lblFooter.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // Add main content controls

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
                new Size(1200, 750);

            this.MinimumSize =
                new Size(1216, 789);

            this.BackColor = Color.White;

            this.Font =
                new Font("Segoe UI", 9);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.Name = "FrmAdminDashboard";

            this.Text =
                "Solemate Management System - " +
                "Admin Dashboard";

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);

            this.Load +=
                this.FrmAdminDashboard_Load;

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
                new Size(216, 40);

            button.BackColor =
                Color.FromArgb(200, 16, 46);

            button.ForeColor = Color.White;

            button.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(163, 13, 37);

            button.TextAlign =
                ContentAlignment.MiddleLeft;

            button.Padding =
                new Padding(12, 0, 0, 0);

            button.Cursor = Cursors.Hand;

            button.UseVisualStyleBackColor = false;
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
                new Size(220, 110);

            panel.BackColor = Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;

            caption.Text = title;

            caption.Location =
                new Point(15, 12);

            caption.Size =
                new Size(190, 30);

            caption.Font =
                new Font("Segoe UI", 10);

            caption.ForeColor = Color.Gray;

            value.Text = "0";

            value.Location =
                new Point(15, 42);

            value.Size =
                new Size(190, 55);

            value.Font =
                new Font("Segoe UI", 30, FontStyle.Bold);

            value.ForeColor =
                Color.FromArgb(200, 16, 46);

            panel.Controls.Add(caption);
            panel.Controls.Add(value);
        }
    }
}
