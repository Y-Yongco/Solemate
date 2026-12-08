namespace SolemateInventoryApp
{
    partial class NotificationsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel pageLayout, footerLayout;
        private System.Windows.Forms.Panel pnlFilters, pnlGrid;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckBox chkUnreadOnly;
        private System.Windows.Forms.DataGridView dgvNotifications;
        private System.Windows.Forms.Label lblEmptyState;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMarkRead;
        private System.Windows.Forms.Button btnMarkAllRead;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing) { if (_unreadFont != null) _unreadFont.Dispose(); if (components != null) components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.chkUnreadOnly = new System.Windows.Forms.CheckBox();
            this.dgvNotifications = new System.Windows.Forms.DataGridView();
            this.lblEmptyState = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMarkAllRead = new System.Windows.Forms.Button();
            this.btnMarkRead = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Inventory notifications";

            this.chkUnreadOnly.AutoSize = true;
            this.chkUnreadOnly.Location = new System.Drawing.Point(28, 16);
            this.chkUnreadOnly.Name = "chkUnreadOnly";
            this.chkUnreadOnly.Size = new System.Drawing.Size(160, 22);
            this.chkUnreadOnly.TabIndex = 1;
            this.chkUnreadOnly.Text = "Show unread only";
            this.chkUnreadOnly.CheckedChanged += new System.EventHandler(this.chkUnreadOnly_CheckedChanged);

            this.dgvNotifications.Name = "dgvNotifications";
            this.dgvNotifications.TabIndex = 2;
            this.dgvNotifications.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotifications_CellDoubleClick);

            this.lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.TabIndex = 3;
            this.lblEmptyState.Text = "No notifications to display.";
            this.lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyState.Visible = false;

            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.TabIndex = 4;

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnMarkRead.Name = "btnMarkRead";
            this.btnMarkRead.TabIndex = 1;
            this.btnMarkRead.Text = "Mark Selected Read";
            this.btnMarkRead.Click += new System.EventHandler(this.btnMarkRead_Click);

            this.btnMarkAllRead.Name = "btnMarkAllRead";
            this.btnMarkAllRead.TabIndex = 2;
            this.btnMarkAllRead.Tag = "Primary";
            this.btnMarkAllRead.Text = "Mark All Read";
            this.btnMarkAllRead.Click += new System.EventHandler(this.btnMarkAllRead_Click);

            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Back";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            // Reserve independent rows for header, filters, scrolling grid and actions.
            // The grid must never extend over the footer when the window is resized.
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.RowCount = 4;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.pageLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.pageLayout.Size = new System.Drawing.Size(1280, 720);
            this.pnlFilters.Size = new System.Drawing.Size(1280, 50);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(28, 0, 28, 16);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFilters.Controls.Add(this.chkUnreadOnly);
            this.dgvNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Controls.Add(this.dgvNotifications);
            this.lblEmptyState.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyState.Height = 32;
            this.pnlGrid.Controls.Add(this.lblEmptyState);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.Padding = new System.Windows.Forms.Padding(22, 10, 22, 10);
            this.footerLayout.ColumnCount = 4;
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnRefresh, 0, 0);
            this.btnMarkRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMarkRead.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnMarkRead, 1, 0);
            this.btnMarkAllRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMarkAllRead.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnMarkAllRead, 2, 0);
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClose.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnClose, 3, 0);
            this.pnlFooter.Controls.Add(this.footerLayout);
            this.pageLayout.Controls.Add(this.pnlHeader, 0, 0);
            this.pageLayout.Controls.Add(this.pnlFilters, 0, 1);
            this.pageLayout.Controls.Add(this.pnlGrid, 0, 2);
            this.pageLayout.Controls.Add(this.pnlFooter, 0, 3);
            this.Controls.Add(this.pageLayout);
            this.KeyPreview = true;
            this.Name = "NotificationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notifications";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NotificationsForm_KeyDown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.footerLayout.ResumeLayout(false);
            this.pageLayout.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}