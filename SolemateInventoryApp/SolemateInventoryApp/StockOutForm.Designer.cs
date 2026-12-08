namespace SolemateInventoryApp
{
    partial class StockOutForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCenterWrapper;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCardTitle, lblGuidance, lblStockPreview, lblValidation;
        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.ComboBox cboItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Label lblRef;
        private System.Windows.Forms.TextBox txtRefNo;
        private System.Windows.Forms.CheckBox chkAuthConfirmed;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnConfirmStockOut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCenterWrapper = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblGuidance = new System.Windows.Forms.Label();
            this.lblStockPreview = new System.Windows.Forms.Label();
            this.lblValidation = new System.Windows.Forms.Label();
            this.lblItem = new System.Windows.Forms.Label();
            this.cboItem = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.lblRef = new System.Windows.Forms.Label();
            this.txtRefNo = new System.Windows.Forms.TextBox();
            this.chkAuthConfirmed = new System.Windows.Forms.CheckBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnConfirmStockOut = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCenterWrapper.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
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
            this.lblTitle.Location = new System.Drawing.Point(28, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Stock out";

            this.pnlCenterWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenterWrapper.AutoScroll = true;
            this.pnlCenterWrapper.Location = new System.Drawing.Point(0, 72);
            this.pnlCenterWrapper.Name = "pnlCenterWrapper";
            this.pnlCenterWrapper.Size = new System.Drawing.Size(1280, 648);
            this.pnlCenterWrapper.TabIndex = 1;
            this.pnlCenterWrapper.Controls.Add(this.pnlCard);

            this.pnlCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.pnlCard.Location = new System.Drawing.Point(12, 12);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(640, 446);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Tag = "Card";
            this.pnlCard.Controls.Add(this.btnConfirmStockOut);
            this.pnlCard.Controls.Add(this.btnBack);
            this.pnlCard.Controls.Add(this.chkAuthConfirmed);
            this.pnlCard.Controls.Add(this.txtRefNo);
            this.pnlCard.Controls.Add(this.lblRef);
            this.pnlCard.Controls.Add(this.numQty);
            this.pnlCard.Controls.Add(this.lblQty);
            this.pnlCard.Controls.Add(this.cboItem);
            this.pnlCard.Controls.Add(this.lblItem);
            this.pnlCard.Controls.Add(this.lblCardTitle);
            this.pnlCard.Controls.Add(this.lblGuidance);
            this.pnlCard.Controls.Add(this.lblStockPreview);
            this.pnlCard.Controls.Add(this.lblValidation);
            this.lblGuidance.Location = new System.Drawing.Point(36, 54);
            this.lblGuidance.Size = new System.Drawing.Size(568, 42);
            this.lblGuidance.ForeColor = System.Drawing.Color.DimGray;
            this.lblGuidance.Text = "Issue available stock. If there is a shortage, submit a stock-issue RF for approval.";
            this.lblStockPreview.Location = new System.Drawing.Point(36, 172);
            this.lblStockPreview.Size = new System.Drawing.Size(568, 42);
            this.lblStockPreview.ForeColor = System.Drawing.Color.DimGray;
            this.lblValidation.Location = new System.Drawing.Point(36, 329);
            this.lblValidation.Size = new System.Drawing.Size(568, 42);
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);

            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblCardTitle.Location = new System.Drawing.Point(36, 26);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(220, 25);
            this.lblCardTitle.TabIndex = 0;
            this.lblCardTitle.Text = "Record Stock Issuance";

            this.lblItem.AutoSize = true;
            this.lblItem.Location = new System.Drawing.Point(36, 104);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(44, 19);
            this.lblItem.TabIndex = 1;
            this.lblItem.Text = "Product (required)";

            this.cboItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItem.Location = new System.Drawing.Point(36, 132);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(568, 28);
            this.cboItem.TabIndex = 2;

            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(36, 221);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(134, 19);
            this.lblQty.TabIndex = 3;
            this.lblQty.Text = "Issuance Quantity:";

            this.numQty.Location = new System.Drawing.Point(36, 247);
            this.numQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(180, 25);
            this.numQty.TabIndex = 4;
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblRef.AutoSize = true;
            this.lblRef.Location = new System.Drawing.Point(244, 221);
            this.lblRef.Name = "lblRef";
            this.lblRef.Size = new System.Drawing.Size(136, 19);
            this.lblRef.TabIndex = 5;
            this.lblRef.Text = "Reference (automatic)";

            this.txtRefNo.Location = new System.Drawing.Point(244, 247);
            this.txtRefNo.Name = "txtRefNo";
            this.txtRefNo.Size = new System.Drawing.Size(360, 25);
            this.txtRefNo.TabIndex = 6;

            this.chkAuthConfirmed.AutoSize = true;
            this.chkAuthConfirmed.Location = new System.Drawing.Point(36, 294);
            this.chkAuthConfirmed.Name = "chkAuthConfirmed";
            this.chkAuthConfirmed.Size = new System.Drawing.Size(340, 23);
            this.chkAuthConfirmed.TabIndex = 7;
            this.chkAuthConfirmed.Text = "I confirm the quantity and authorization to issue stock";

            this.btnBack.Location = new System.Drawing.Point(36, 382);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(190, 48);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.btnConfirmStockOut.Location = new System.Drawing.Point(384, 382);
            this.btnConfirmStockOut.Name = "btnConfirmStockOut";
            this.btnConfirmStockOut.Size = new System.Drawing.Size(220, 48);
            this.btnConfirmStockOut.TabIndex = 9;
            this.btnConfirmStockOut.Tag = "Primary";
            this.btnConfirmStockOut.Text = "Record stock out";
            this.btnConfirmStockOut.Click += new System.EventHandler(this.btnConfirmStockOut_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlCenterWrapper);
            this.Controls.Add(this.pnlHeader);
            this.Name = "StockOutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock-Out / Issuance";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCenterWrapper.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
        }
    }
}