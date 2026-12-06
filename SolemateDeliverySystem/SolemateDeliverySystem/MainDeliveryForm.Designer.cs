namespace SolemateDeliverySystem
{
    partial class MainDeliveryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSessionInfo;
        private System.Windows.Forms.ComboBox cboActiveUser;
        private System.Windows.Forms.Label lblSwitchUser;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Button btnDispatchReceive;
        private System.Windows.Forms.Button btnFinalizeDelivery;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlKpiRow;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpi1Caption;
        private System.Windows.Forms.Label lblKpiInTransit;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpi2Caption;
        private System.Windows.Forms.Label lblKpiDiscrepancy;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpi3Caption;
        private System.Windows.Forms.Label lblKpiPartial;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpi4Caption;
        private System.Windows.Forms.Label lblKpiCompleted;
        private System.Windows.Forms.Panel pnlKpi5;
        private System.Windows.Forms.Label lblKpi5Caption;
        private System.Windows.Forms.Label lblKpiAlerts;
        private System.Windows.Forms.DataGridView dgvDeliveries;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSessionInfo = new System.Windows.Forms.Label();
            this.lblSwitchUser = new System.Windows.Forms.Label();
            this.cboActiveUser = new System.Windows.Forms.ComboBox();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnDispatchReceive = new System.Windows.Forms.Button();
            this.btnFinalizeDelivery = new System.Windows.Forms.Button();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlKpiRow = new System.Windows.Forms.Panel();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpi1Caption = new System.Windows.Forms.Label();
            this.lblKpiInTransit = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpi2Caption = new System.Windows.Forms.Label();
            this.lblKpiDiscrepancy = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpi3Caption = new System.Windows.Forms.Label();
            this.lblKpiPartial = new System.Windows.Forms.Label();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpi4Caption = new System.Windows.Forms.Label();
            this.lblKpiCompleted = new System.Windows.Forms.Label();
            this.pnlKpi5 = new System.Windows.Forms.Panel();
            this.lblKpi5Caption = new System.Windows.Forms.Label();
            this.lblKpiAlerts = new System.Windows.Forms.Label();
            this.dgvDeliveries = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlKpiRow.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.pnlKpi5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 72);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            this.pnlHeader.Controls.Add(this.cboActiveUser);
            this.pnlHeader.Controls.Add(this.lblSwitchUser);
            this.pnlHeader.Controls.Add(this.lblSessionInfo);
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(375, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Solemate Delivery & Receiving System";

            this.lblSessionInfo.AutoSize = true;
            this.lblSessionInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSessionInfo.ForeColor = System.Drawing.Color.White;
            this.lblSessionInfo.Location = new System.Drawing.Point(540, 24);
            this.lblSessionInfo.Name = "lblSessionInfo";
            this.lblSessionInfo.Size = new System.Drawing.Size(260, 19);
            this.lblSessionInfo.TabIndex = 1;
            this.lblSessionInfo.Text = "Active User: System Admin | Role: Admin";

            this.lblSwitchUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSwitchUser.AutoSize = true;
            this.lblSwitchUser.ForeColor = System.Drawing.Color.White;
            this.lblSwitchUser.Location = new System.Drawing.Point(865, 24);
            this.lblSwitchUser.Name = "lblSwitchUser";
            this.lblSwitchUser.Size = new System.Drawing.Size(95, 19);
            this.lblSwitchUser.TabIndex = 2;
            this.lblSwitchUser.Text = "Switch Role:";

            this.cboActiveUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboActiveUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActiveUser.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.cboActiveUser.Location = new System.Drawing.Point(968, 20);
            this.cboActiveUser.Name = "cboActiveUser";
            this.cboActiveUser.Size = new System.Drawing.Size(288, 28);
            this.cboActiveUser.TabIndex = 3;
            this.cboActiveUser.SelectedIndexChanged += new System.EventHandler(this.cboActiveUser_SelectedIndexChanged);

            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 72);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1280, 68);
            this.pnlTopBar.TabIndex = 1;
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.btnNotifications);
            this.pnlTopBar.Controls.Add(this.btnFinalizeDelivery);
            this.pnlTopBar.Controls.Add(this.btnDispatchReceive);

            this.btnDispatchReceive.Location = new System.Drawing.Point(24, 14);
            this.btnDispatchReceive.Name = "btnDispatchReceive";
            this.btnDispatchReceive.Size = new System.Drawing.Size(310, 42);
            this.btnDispatchReceive.TabIndex = 0;
            this.btnDispatchReceive.Tag = "Primary";
            this.btnDispatchReceive.Text = "Dispatch / Receive & Inspect Delivery";
            this.btnDispatchReceive.Click += new System.EventHandler(this.btnDispatchReceive_Click);

            this.btnFinalizeDelivery.Location = new System.Drawing.Point(348, 14);
            this.btnFinalizeDelivery.Name = "btnFinalizeDelivery";
            this.btnFinalizeDelivery.Size = new System.Drawing.Size(310, 42);
            this.btnFinalizeDelivery.TabIndex = 1;
            this.btnFinalizeDelivery.Text = "Finalize / Discrepancy Review (Admin)";
            this.btnFinalizeDelivery.Click += new System.EventHandler(this.btnFinalizeDelivery_Click);

            this.btnNotifications.Location = new System.Drawing.Point(672, 14);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(210, 42);
            this.btnNotifications.TabIndex = 2;
            this.btnNotifications.Text = "Delivery Alerts";
            this.btnNotifications.Click += new System.EventHandler(this.btnNotifications_Click);

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(1116, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 42);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.pnlKpiRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpiRow.Location = new System.Drawing.Point(0, 140);
            this.pnlKpiRow.Name = "pnlKpiRow";
            this.pnlKpiRow.Size = new System.Drawing.Size(1280, 96);
            this.pnlKpiRow.TabIndex = 2;
            this.pnlKpiRow.Controls.Add(this.pnlKpi5);
            this.pnlKpiRow.Controls.Add(this.pnlKpi4);
            this.pnlKpiRow.Controls.Add(this.pnlKpi3);
            this.pnlKpiRow.Controls.Add(this.pnlKpi2);
            this.pnlKpiRow.Controls.Add(this.pnlKpi1);

            this.pnlKpi1.Location = new System.Drawing.Point(24, 8);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(230, 80);
            this.pnlKpi1.TabIndex = 0;
            this.pnlKpi1.Tag = "Card";
            this.pnlKpi1.Controls.Add(this.lblKpiInTransit);
            this.pnlKpi1.Controls.Add(this.lblKpi1Caption);

            this.lblKpi1Caption.AutoSize = true;
            this.lblKpi1Caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Caption.Location = new System.Drawing.Point(12, 10);
            this.lblKpi1Caption.Name = "lblKpi1Caption";
            this.lblKpi1Caption.Size = new System.Drawing.Size(75, 15);
            this.lblKpi1Caption.TabIndex = 0;
            this.lblKpi1Caption.Text = "IN TRANSIT";

            this.lblKpiInTransit.AutoSize = true;
            this.lblKpiInTransit.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiInTransit.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKpiInTransit.Location = new System.Drawing.Point(12, 34);
            this.lblKpiInTransit.Name = "lblKpiInTransit";
            this.lblKpiInTransit.Size = new System.Drawing.Size(34, 32);
            this.lblKpiInTransit.TabIndex = 1;
            this.lblKpiInTransit.Text = "0";

            this.pnlKpi2.Location = new System.Drawing.Point(272, 8);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(230, 80);
            this.pnlKpi2.TabIndex = 1;
            this.pnlKpi2.Tag = "Card";
            this.pnlKpi2.Controls.Add(this.lblKpiDiscrepancy);
            this.pnlKpi2.Controls.Add(this.lblKpi2Caption);

            this.lblKpi2Caption.AutoSize = true;
            this.lblKpi2Caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Caption.Location = new System.Drawing.Point(12, 10);
            this.lblKpi2Caption.Name = "lblKpi2Caption";
            this.lblKpi2Caption.Size = new System.Drawing.Size(95, 15);
            this.lblKpi2Caption.TabIndex = 0;
            this.lblKpi2Caption.Text = "DISCREPANCY";

            this.lblKpiDiscrepancy.AutoSize = true;
            this.lblKpiDiscrepancy.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiDiscrepancy.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKpiDiscrepancy.Location = new System.Drawing.Point(12, 34);
            this.lblKpiDiscrepancy.Name = "lblKpiDiscrepancy";
            this.lblKpiDiscrepancy.Size = new System.Drawing.Size(34, 32);
            this.lblKpiDiscrepancy.TabIndex = 1;
            this.lblKpiDiscrepancy.Text = "0";

            this.pnlKpi3.Location = new System.Drawing.Point(520, 8);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(230, 80);
            this.pnlKpi3.TabIndex = 2;
            this.pnlKpi3.Tag = "Card";
            this.pnlKpi3.Controls.Add(this.lblKpiPartial);
            this.pnlKpi3.Controls.Add(this.lblKpi3Caption);

            this.lblKpi3Caption.AutoSize = true;
            this.lblKpi3Caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Caption.Location = new System.Drawing.Point(12, 10);
            this.lblKpi3Caption.Name = "lblKpi3Caption";
            this.lblKpi3Caption.Size = new System.Drawing.Size(60, 15);
            this.lblKpi3Caption.TabIndex = 0;
            this.lblKpi3Caption.Text = "PARTIAL";

            this.lblKpiPartial.AutoSize = true;
            this.lblKpiPartial.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiPartial.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKpiPartial.Location = new System.Drawing.Point(12, 34);
            this.lblKpiPartial.Name = "lblKpiPartial";
            this.lblKpiPartial.Size = new System.Drawing.Size(34, 32);
            this.lblKpiPartial.TabIndex = 1;
            this.lblKpiPartial.Text = "0";

            this.pnlKpi4.Location = new System.Drawing.Point(768, 8);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(230, 80);
            this.pnlKpi4.TabIndex = 3;
            this.pnlKpi4.Tag = "Card";
            this.pnlKpi4.Controls.Add(this.lblKpiCompleted);
            this.pnlKpi4.Controls.Add(this.lblKpi4Caption);

            this.lblKpi4Caption.AutoSize = true;
            this.lblKpi4Caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi4Caption.Location = new System.Drawing.Point(12, 10);
            this.lblKpi4Caption.Name = "lblKpi4Caption";
            this.lblKpi4Caption.Size = new System.Drawing.Size(80, 15);
            this.lblKpi4Caption.TabIndex = 0;
            this.lblKpi4Caption.Text = "COMPLETED";

            this.lblKpiCompleted.AutoSize = true;
            this.lblKpiCompleted.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiCompleted.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKpiCompleted.Location = new System.Drawing.Point(12, 34);
            this.lblKpiCompleted.Name = "lblKpiCompleted";
            this.lblKpiCompleted.Size = new System.Drawing.Size(34, 32);
            this.lblKpiCompleted.TabIndex = 1;
            this.lblKpiCompleted.Text = "0";

            this.pnlKpi5.Location = new System.Drawing.Point(1016, 8);
            this.pnlKpi5.Name = "pnlKpi5";
            this.pnlKpi5.Size = new System.Drawing.Size(240, 80);
            this.pnlKpi5.TabIndex = 4;
            this.pnlKpi5.Tag = "Card";
            this.pnlKpi5.Controls.Add(this.lblKpiAlerts);
            this.pnlKpi5.Controls.Add(this.lblKpi5Caption);

            this.lblKpi5Caption.AutoSize = true;
            this.lblKpi5Caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi5Caption.Location = new System.Drawing.Point(12, 10);
            this.lblKpi5Caption.Name = "lblKpi5Caption";
            this.lblKpi5Caption.Size = new System.Drawing.Size(110, 15);
            this.lblKpi5Caption.TabIndex = 0;
            this.lblKpi5Caption.Text = "UNREAD ALERTS";

            this.lblKpiAlerts.AutoSize = true;
            this.lblKpiAlerts.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiAlerts.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKpiAlerts.Location = new System.Drawing.Point(12, 34);
            this.lblKpiAlerts.Name = "lblKpiAlerts";
            this.lblKpiAlerts.Size = new System.Drawing.Size(34, 32);
            this.lblKpiAlerts.TabIndex = 1;
            this.lblKpiAlerts.Text = "0";

            this.dgvDeliveries.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDeliveries.Location = new System.Drawing.Point(24, 248);
            this.dgvDeliveries.Name = "dgvDeliveries";
            this.dgvDeliveries.Size = new System.Drawing.Size(1232, 448);
            this.dgvDeliveries.TabIndex = 3;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.dgvDeliveries);
            this.Controls.Add(this.pnlKpiRow);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainDeliveryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Solemate Delivery & Receiving System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlKpiRow.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlKpi5.ResumeLayout(false);
            this.pnlKpi5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).EndInit();
            this.ResumeLayout(false);
        }
    }
}