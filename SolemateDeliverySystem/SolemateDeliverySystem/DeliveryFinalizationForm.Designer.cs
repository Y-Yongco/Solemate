namespace SolemateDeliverySystem
{
    partial class DeliveryFinalizationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlTopControls;
        private System.Windows.Forms.Label lblSelectDelivery;
        private System.Windows.Forms.ComboBox cboDelivery;
        private System.Windows.Forms.Label lblPendingBalanceSummary;
        private System.Windows.Forms.DataGridView dgvDeliveryItems;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFinalStatus;
        private System.Windows.Forms.ComboBox cboFinalStatus;
        private System.Windows.Forms.Button btnFinalizeDelivery;
        private System.Windows.Forms.Button btnSkipStockInClose;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTopControls = new System.Windows.Forms.Panel();
            this.lblSelectDelivery = new System.Windows.Forms.Label();
            this.cboDelivery = new System.Windows.Forms.ComboBox();
            this.lblPendingBalanceSummary = new System.Windows.Forms.Label();
            this.dgvDeliveryItems = new System.Windows.Forms.DataGridView();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFinalStatus = new System.Windows.Forms.Label();
            this.cboFinalStatus = new System.Windows.Forms.ComboBox();
            this.btnFinalizeDelivery = new System.Windows.Forms.Button();
            this.btnSkipStockInClose = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlTopControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryItems)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 72);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Admin Delivery Finalization & Balance Review";

            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 72);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1280, 88);
            this.pnlTopControls.TabIndex = 1;
            this.pnlTopControls.Controls.Add(this.lblPendingBalanceSummary);
            this.pnlTopControls.Controls.Add(this.cboDelivery);
            this.pnlTopControls.Controls.Add(this.lblSelectDelivery);

            this.lblSelectDelivery.AutoSize = true;
            this.lblSelectDelivery.Location = new System.Drawing.Point(24, 14);
            this.lblSelectDelivery.Name = "lblSelectDelivery";
            this.lblSelectDelivery.Size = new System.Drawing.Size(110, 19);
            this.lblSelectDelivery.TabIndex = 0;
            this.lblSelectDelivery.Text = "Select Delivery:";

            this.cboDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDelivery.Location = new System.Drawing.Point(24, 38);
            this.cboDelivery.Name = "cboDelivery";
            this.cboDelivery.Size = new System.Drawing.Size(450, 28);
            this.cboDelivery.TabIndex = 1;
            this.cboDelivery.SelectedIndexChanged += new System.EventHandler(this.cboDelivery_SelectedIndexChanged);

            this.lblPendingBalanceSummary.AutoSize = true;
            this.lblPendingBalanceSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPendingBalanceSummary.Location = new System.Drawing.Point(496, 42);
            this.lblPendingBalanceSummary.Name = "lblPendingBalanceSummary";
            this.lblPendingBalanceSummary.Size = new System.Drawing.Size(340, 19);
            this.lblPendingBalanceSummary.TabIndex = 2;
            this.lblPendingBalanceSummary.Text = "Pending Balance Summary: Loading...";

            this.dgvDeliveryItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDeliveryItems.Location = new System.Drawing.Point(24, 170);
            this.dgvDeliveryItems.Name = "dgvDeliveryItems";
            this.dgvDeliveryItems.Size = new System.Drawing.Size(1232, 456);
            this.dgvDeliveryItems.TabIndex = 2;

            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 640);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1280, 80);
            this.pnlFooter.TabIndex = 3;
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.btnSkipStockInClose);
            this.pnlFooter.Controls.Add(this.btnFinalizeDelivery);
            this.pnlFooter.Controls.Add(this.cboFinalStatus);
            this.pnlFooter.Controls.Add(this.lblFinalStatus);

            this.lblFinalStatus.AutoSize = true;
            this.lblFinalStatus.Location = new System.Drawing.Point(24, 28);
            this.lblFinalStatus.Name = "lblFinalStatus";
            this.lblFinalStatus.Size = new System.Drawing.Size(95, 19);
            this.lblFinalStatus.TabIndex = 0;
            this.lblFinalStatus.Text = "Final Status:";

            this.cboFinalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFinalStatus.Location = new System.Drawing.Point(126, 24);
            this.cboFinalStatus.Name = "cboFinalStatus";
            this.cboFinalStatus.Size = new System.Drawing.Size(160, 28);
            this.cboFinalStatus.TabIndex = 1;

            this.btnFinalizeDelivery.Location = new System.Drawing.Point(300, 18);
            this.btnFinalizeDelivery.Name = "btnFinalizeDelivery";
            this.btnFinalizeDelivery.Size = new System.Drawing.Size(320, 42);
            this.btnFinalizeDelivery.TabIndex = 2;
            this.btnFinalizeDelivery.Tag = "Primary";
            this.btnFinalizeDelivery.Text = "Finalize / Keep Pending Balance";
            this.btnFinalizeDelivery.Click += new System.EventHandler(this.btnFinalizeDelivery_Click);

            this.btnSkipStockInClose.Location = new System.Drawing.Point(634, 18);
            this.btnSkipStockInClose.Name = "btnSkipStockInClose";
            this.btnSkipStockInClose.Size = new System.Drawing.Size(310, 42);
            this.btnSkipStockInClose.TabIndex = 3;
            this.btnSkipStockInClose.Text = "Skip Stock-In & Mark for Closing";
            this.btnSkipStockInClose.Click += new System.EventHandler(this.btnSkipStockInClose_Click);

            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(1076, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(180, 42);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Back to Dashboard";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.dgvDeliveryItems);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlTopControls);
            this.Controls.Add(this.pnlHeader);
            this.Name = "DeliveryFinalizationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Delivery Finalization";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTopControls.ResumeLayout(false);
            this.pnlTopControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryItems)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}