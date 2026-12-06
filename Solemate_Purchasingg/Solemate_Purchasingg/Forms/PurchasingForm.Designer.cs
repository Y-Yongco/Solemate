using System;
using System.Drawing;
using System.Windows.Forms;

namespace SolematePurchasing.Forms
{
    partial class PurchasingForm
    {
        private TableLayoutPanel content;
        private TableLayoutPanel actions;
        private Panel header;
        private PictureBox logo;

        private Label label1;
        private Label label2;
        private Label lblStatus;

        private DataGridView grid;

        private Button btnRequirements;
        private Button btnEstimates;
        private Button btnApproval;
        private Button btnOrders;
        private Button btnDelivery;
        private Button btnSuppliers;
        private Button btnRefresh;

        private void InitializeComponent()
        {
            // =========================================
            // INITIALIZE ALL CONTROLS
            // =========================================

            this.content = new TableLayoutPanel();
            this.actions = new TableLayoutPanel();
            this.header = new Panel();
            this.logo = new PictureBox();

            this.label1 = new Label();
            this.label2 = new Label();
            this.lblStatus = new Label();

            this.grid = new DataGridView();

            this.btnRequirements = new Button();
            this.btnEstimates = new Button();
            this.btnApproval = new Button();
            this.btnOrders = new Button();
            this.btnDelivery = new Button();
            this.btnSuppliers = new Button();
            this.btnRefresh = new Button();

            this.SuspendLayout();

            this.content.SuspendLayout();
            this.actions.SuspendLayout();
            this.header.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                this.logo).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                this.grid).BeginInit();

            // =========================================
            // CONTROL NAMES
            // =========================================

            this.content.Name = "content";
            this.actions.Name = "actions";
            this.header.Name = "header";
            this.logo.Name = "logo";

            this.label1.Name = "label1";
            this.label2.Name = "label2";
            this.lblStatus.Name = "lblStatus";

            this.grid.Name = "grid";

            this.btnRequirements.Name = "btnRequirements";
            this.btnEstimates.Name = "btnEstimates";
            this.btnApproval.Name = "btnApproval";
            this.btnOrders.Name = "btnOrders";
            this.btnDelivery.Name = "btnDelivery";
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnRefresh.Name = "btnRefresh";

            // =========================================
            // MAIN CONTENT LAYOUT
            // =========================================

            this.content.Dock = DockStyle.Fill;

            this.content.ColumnCount = 1;
            this.content.RowCount = 4;

            this.content.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            // Header
            this.content.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110F));

            // Navigation buttons
            this.content.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 150F));

            // Dashboard table
            this.content.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // Status information
            this.content.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            // =========================================
            // HEADER PANEL
            // =========================================

            this.header.Dock = DockStyle.Fill;

            this.header.Margin = new Padding(0);

            this.header.BackColor =
                Color.FromArgb(204, 12, 49);

            // =========================================
            // COMPANY LOGO
            // =========================================

            this.logo.Location = new Point(20, 15);

            this.logo.Size = new Size(80, 80);

            this.logo.SizeMode = PictureBoxSizeMode.Zoom;

            this.logo.BackColor = Color.White;

            // =========================================
            // MAIN TITLE
            // =========================================

            this.label1.Text = "Purchasing Management";

            this.label1.Location = new Point(116, 15);

            this.label1.AutoSize = true;

            this.label1.Font =
                new Font(
                    "Segoe UI",
                    23F,
                    FontStyle.Bold);

            this.label1.ForeColor = Color.White;

            // =========================================
            // HEADER DESCRIPTION
            // =========================================

            this.label2.Text =
                "Manage shortages, vendor estimates, " +
                "approvals, orders and deliveries.";

            this.label2.Location = new Point(120, 65);

            this.label2.AutoSize = true;

            this.label2.Font =
                new Font("Segoe UI", 10F);

            this.label2.ForeColor = Color.White;

            // Attach header controls

            this.header.Controls.Add(this.logo);
            this.header.Controls.Add(this.label1);
            this.header.Controls.Add(this.label2);

            // =========================================
            // NAVIGATION BUTTON LAYOUT
            // =========================================

            this.actions.Dock = DockStyle.Fill;

            this.actions.Margin =
                new Padding(20, 12, 20, 8);

            this.actions.ColumnCount = 3;

            this.actions.RowCount = 3;

            // Three equal-width columns

            this.actions.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    33.3333F));

            this.actions.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    33.3333F));

            this.actions.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    33.3333F));

            // Three equal-height rows

            this.actions.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    33.3333F));

            this.actions.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    33.3333F));

            this.actions.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    33.3333F));

            // =========================================
            // PURCHASE REQUIREMENTS BUTTON
            // =========================================

            this.btnRequirements.Text =
                "Purchase Requirements";

            this.btnRequirements.Dock =
                DockStyle.Fill;

            this.btnRequirements.Margin =
                new Padding(4);

            this.btnRequirements.FlatStyle =
                FlatStyle.Flat;

            this.btnRequirements.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnRequirements.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnRequirements.ForeColor =
                Color.White;

            this.btnRequirements.UseVisualStyleBackColor =
                false;

            this.btnRequirements.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnRequirements.Cursor =
                Cursors.Hand;

            this.btnRequirements.Click +=
                new EventHandler(
                    this.btnRequirements_Click);

            this.actions.Controls.Add(
                this.btnRequirements, 0, 0);

            // =========================================
            // VENDOR ESTIMATES BUTTON
            // =========================================

            this.btnEstimates.Text =
                "Vendor Estimates";

            this.btnEstimates.Dock =
                DockStyle.Fill;

            this.btnEstimates.Margin =
                new Padding(4);

            this.btnEstimates.FlatStyle =
                FlatStyle.Flat;

            this.btnEstimates.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnEstimates.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnEstimates.ForeColor =
                Color.White;

            this.btnEstimates.UseVisualStyleBackColor =
                false;

            this.btnEstimates.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnEstimates.Cursor =
                Cursors.Hand;

            this.btnEstimates.Click +=
                new EventHandler(
                    this.btnEstimates_Click);

            this.actions.Controls.Add(
                this.btnEstimates, 1, 0);

            // =========================================
            // BUDGET AND APPROVAL BUTTON
            // =========================================

            this.btnApproval.Text =
                "Budget & Approval";

            this.btnApproval.Dock =
                DockStyle.Fill;

            this.btnApproval.Margin =
                new Padding(4);

            this.btnApproval.FlatStyle =
                FlatStyle.Flat;

            this.btnApproval.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnApproval.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnApproval.ForeColor =
                Color.White;

            this.btnApproval.UseVisualStyleBackColor =
                false;

            this.btnApproval.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnApproval.Cursor =
                Cursors.Hand;

            this.btnApproval.Click +=
                new EventHandler(
                    this.btnApproval_Click);

            this.actions.Controls.Add(
                this.btnApproval, 2, 0);

            // =========================================
            // PURCHASE ORDERS BUTTON
            // =========================================

            this.btnOrders.Text =
                "Purchase Orders";

            this.btnOrders.Dock =
                DockStyle.Fill;

            this.btnOrders.Margin =
                new Padding(4);

            this.btnOrders.FlatStyle =
                FlatStyle.Flat;

            this.btnOrders.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnOrders.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnOrders.ForeColor =
                Color.White;

            this.btnOrders.UseVisualStyleBackColor =
                false;

            this.btnOrders.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnOrders.Cursor =
                Cursors.Hand;

            this.btnOrders.Click +=
                new EventHandler(
                    this.btnOrders_Click);

            this.actions.Controls.Add(
                this.btnOrders, 0, 1);

            // =========================================
            // DELIVERY MONITORING BUTTON
            // =========================================

            this.btnDelivery.Text =
                "Delivery Monitoring";

            this.btnDelivery.Dock =
                DockStyle.Fill;

            this.btnDelivery.Margin =
                new Padding(4);

            this.btnDelivery.FlatStyle =
                FlatStyle.Flat;

            this.btnDelivery.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnDelivery.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnDelivery.ForeColor =
                Color.White;

            this.btnDelivery.UseVisualStyleBackColor =
                false;

            this.btnDelivery.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnDelivery.Cursor =
                Cursors.Hand;

            this.btnDelivery.Click +=
                new EventHandler(
                    this.btnDelivery_Click);

            this.actions.Controls.Add(
                this.btnDelivery, 1, 1);

            // =========================================
            // SUPPLIERS BUTTON
            // =========================================

            this.btnSuppliers.Text =
                "Suppliers";

            this.btnSuppliers.Dock =
                DockStyle.Fill;

            this.btnSuppliers.Margin =
                new Padding(4);

            this.btnSuppliers.FlatStyle =
                FlatStyle.Flat;

            this.btnSuppliers.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnSuppliers.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnSuppliers.ForeColor =
                Color.White;

            this.btnSuppliers.UseVisualStyleBackColor =
                false;

            this.btnSuppliers.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnSuppliers.Cursor =
                Cursors.Hand;

            this.btnSuppliers.Click +=
                new EventHandler(
                    this.btnSuppliers_Click);

            this.actions.Controls.Add(
                this.btnSuppliers, 2, 1);

            // =========================================
            // REFRESH BUTTON
            // =========================================

            this.btnRefresh.Text =
                "Refresh";

            this.btnRefresh.Dock =
                DockStyle.Fill;

            this.btnRefresh.Margin =
                new Padding(4);

            this.btnRefresh.FlatStyle =
                FlatStyle.Flat;

            this.btnRefresh.FlatAppearance.BorderColor =
                Color.FromArgb(204, 12, 49);

            this.btnRefresh.BackColor =
                Color.FromArgb(204, 12, 49);

            this.btnRefresh.ForeColor =
                Color.White;

            this.btnRefresh.UseVisualStyleBackColor =
                false;

            this.btnRefresh.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            this.btnRefresh.Cursor =
                Cursors.Hand;

            this.btnRefresh.Click +=
                new EventHandler(
                    this.btnRefresh_Click);

            this.actions.Controls.Add(
                this.btnRefresh, 0, 2);

            // =========================================
            // DASHBOARD DATA GRID VIEW
            // =========================================

            this.grid.Dock = DockStyle.Fill;

            this.grid.Margin =
                new Padding(24, 4, 24, 4);

            this.grid.BackgroundColor =
                Color.White;

            this.grid.ReadOnly = true;

            this.grid.AllowUserToAddRows = false;

            this.grid.AllowUserToDeleteRows = false;

            this.grid.MultiSelect = false;

            this.grid.RowHeadersVisible = false;

            this.grid.AutoGenerateColumns = true;

            this.grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.grid.EnableHeadersVisualStyles =
                false;

            // =========================================
            // GRID HEADER COLORS
            // =========================================

            this.grid.ColumnHeadersDefaultCellStyle
                .BackColor =
                    Color.FromArgb(204, 12, 49);

            this.grid.ColumnHeadersDefaultCellStyle
                .ForeColor =
                    Color.White;

            this.grid.ColumnHeadersDefaultCellStyle
                .SelectionBackColor =
                    Color.FromArgb(204, 12, 49);

            this.grid.ColumnHeadersDefaultCellStyle
                .SelectionForeColor =
                    Color.White;

            // =========================================
            // GRID ROW COLORS
            // =========================================

            this.grid.DefaultCellStyle
                .SelectionBackColor =
                    Color.FromArgb(255, 226, 233);

            this.grid.DefaultCellStyle
                .SelectionForeColor =
                    Color.Black;

            this.grid.AlternatingRowsDefaultCellStyle
                .BackColor =
                    Color.FromArgb(248, 248, 248);

            this.grid.RowTemplate.Height = 34;

            this.grid.ColumnHeadersHeight = 36;

            // =========================================
            // STATUS LABEL
            // =========================================

            this.lblStatus.Text = "Not loaded";

            this.lblStatus.Dock = DockStyle.Fill;

            this.lblStatus.Margin =
                new Padding(24, 0, 24, 0);

            this.lblStatus.TextAlign =
                ContentAlignment.MiddleLeft;

            this.lblStatus.AutoEllipsis = true;

            // =========================================
            // ATTACH ALL PANELS TO MAIN CONTENT
            // =========================================

            this.content.Controls.Add(
                this.header, 0, 0);

            this.content.Controls.Add(
                this.actions, 0, 1);

            this.content.Controls.Add(
                this.grid, 0, 2);

            this.content.Controls.Add(
                this.lblStatus, 0, 3);

            // Attach main layout to form

            this.Controls.Add(this.content);

            // =========================================
            // FORM PROPERTIES
            // =========================================

            this.Name = "PurchasingForm";

            this.Text =
                "Solemate Management System - " +
                "Purchasing Management";

            this.BackColor = Color.White;

            this.Font =
                new Font("Segoe UI", 10F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(1120, 650);

            this.MinimumSize =
                new Size(850, 550);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            // =========================================
            // FINISH INITIALIZATION
            // =========================================

            ((System.ComponentModel.ISupportInitialize)
                this.logo).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                this.grid).EndInit();

            this.header.ResumeLayout(false);

            this.actions.ResumeLayout(false);

            this.content.ResumeLayout(false);

            this.ResumeLayout(false);

            this.PerformLayout();
        }
    }
}