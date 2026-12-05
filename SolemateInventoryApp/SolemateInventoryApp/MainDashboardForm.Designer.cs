namespace SolemateInventoryApp
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSession;
        private System.Windows.Forms.Panel pnlCenterWrapper;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnStockOut;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSession = new System.Windows.Forms.Label();
            this.pnlCenterWrapper = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnStockOut = new System.Windows.Forms.Button();
            this.btnStockIn = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlCenterWrapper.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSession);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1097, 66);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Solemate Inventory Process Dashboard";
            // 
            // lblSession
            // 
            this.lblSession.AutoSize = true;
            this.lblSession.ForeColor = System.Drawing.Color.White;
            this.lblSession.Location = new System.Drawing.Point(24, 40);
            this.lblSession.Name = "lblSession";
            this.lblSession.Size = new System.Drawing.Size(65, 13);
            this.lblSession.TabIndex = 1;
            this.lblSession.Text = "User: | Role:";
            // 
            // pnlCenterWrapper
            // 
            this.pnlCenterWrapper.Controls.Add(this.pnlCard);
            this.pnlCenterWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenterWrapper.Location = new System.Drawing.Point(0, 66);
            this.pnlCenterWrapper.Name = "pnlCenterWrapper";
            this.pnlCenterWrapper.Size = new System.Drawing.Size(1097, 558);
            this.pnlCenterWrapper.TabIndex = 1;
            // 
            // pnlCard
            // 
            this.pnlCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlCard.Controls.Add(this.btnLogout);
            this.pnlCard.Controls.Add(this.btnNotifications);
            this.pnlCard.Controls.Add(this.btnHistory);
            this.pnlCard.Controls.Add(this.btnStockOut);
            this.pnlCard.Controls.Add(this.btnStockIn);
            this.pnlCard.Controls.Add(this.btnInventory);
            this.pnlCard.Controls.Add(this.lblStats);
            this.pnlCard.Location = new System.Drawing.Point(197, 107);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(703, 344);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Tag = "Card";
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(552, 276);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 38);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNotifications
            // 
            this.btnNotifications.Location = new System.Drawing.Point(31, 276);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(260, 38);
            this.btnNotifications.TabIndex = 5;
            this.btnNotifications.Tag = "Primary";
            this.btnNotifications.Text = "Notifications";
            this.btnNotifications.Click += new System.EventHandler(this.btnNotifications_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Location = new System.Drawing.Point(362, 154);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(310, 66);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "Transaction History";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnStockOut
            // 
            this.btnStockOut.Location = new System.Drawing.Point(31, 154);
            this.btnStockOut.Name = "btnStockOut";
            this.btnStockOut.Size = new System.Drawing.Size(310, 66);
            this.btnStockOut.TabIndex = 3;
            this.btnStockOut.Tag = "Primary";
            this.btnStockOut.Text = "Stock-Out / Issuance";
            this.btnStockOut.Click += new System.EventHandler(this.btnStockOut_Click);
            // 
            // btnStockIn
            // 
            this.btnStockIn.Location = new System.Drawing.Point(362, 71);
            this.btnStockIn.Name = "btnStockIn";
            this.btnStockIn.Size = new System.Drawing.Size(310, 66);
            this.btnStockIn.TabIndex = 2;
            this.btnStockIn.Tag = "Primary";
            this.btnStockIn.Text = "Stock-In / Receiving";
            this.btnStockIn.Click += new System.EventHandler(this.btnStockIn_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.Location = new System.Drawing.Point(31, 71);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(310, 66);
            this.btnInventory.TabIndex = 1;
            this.btnInventory.Tag = "Primary";
            this.btnInventory.Text = "Item Inventory & Low-Stock";
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStats.Location = new System.Drawing.Point(31, 28);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(147, 20);
            this.lblStats.TabIndex = 0;
            this.lblStats.Text = "Loading summary...";
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1097, 624);
            this.Controls.Add(this.pnlCenterWrapper);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Solemate Inventory Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCenterWrapper.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}