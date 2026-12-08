namespace SolemateInventoryApp
{
    partial class StockInForm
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
        private System.Windows.Forms.NumericUpDown numAcceptedQty;
        private System.Windows.Forms.Label lblRef;
        private System.Windows.Forms.TextBox txtRefNo;
        private System.Windows.Forms.CheckBox chkInspectConfirmed;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnConfirmStockIn;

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
            this.numAcceptedQty = new System.Windows.Forms.NumericUpDown();
            this.lblRef = new System.Windows.Forms.Label();
            this.txtRefNo = new System.Windows.Forms.TextBox();
            this.chkInspectConfirmed = new System.Windows.Forms.CheckBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnConfirmStockIn = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCenterWrapper.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAcceptedQty)).BeginInit();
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
            this.lblTitle.Text = "Stock in";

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
            this.pnlCard.Controls.Add(this.btnConfirmStockIn);
            this.pnlCard.Controls.Add(this.btnBack);
            this.pnlCard.Controls.Add(this.chkInspectConfirmed);
            this.pnlCard.Controls.Add(this.txtRefNo);
            this.pnlCard.Controls.Add(this.lblRef);
            this.pnlCard.Controls.Add(this.numAcceptedQty);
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
            this.lblGuidance.Text = "For PO deliveries, use Purchasing > Receive / inspect. This form records other incoming stock.";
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
            this.lblCardTitle.Text = "Record Incoming Stock";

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
            this.lblQty.Text = "Accepted Quantity:";

            this.numAcceptedQty.Location = new System.Drawing.Point(36, 247);
            this.numAcceptedQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAcceptedQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAcceptedQty.Name = "numAcceptedQty";
            this.numAcceptedQty.Size = new System.Drawing.Size(180, 25);
            this.numAcceptedQty.TabIndex = 4;
            this.numAcceptedQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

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

            this.chkInspectConfirmed.AutoSize = true;
            this.chkInspectConfirmed.Location = new System.Drawing.Point(36, 294);
            this.chkInspectConfirmed.Name = "chkInspectConfirmed";
            this.chkInspectConfirmed.Size = new System.Drawing.Size(340, 23);
            this.chkInspectConfirmed.TabIndex = 7;
            this.chkInspectConfirmed.Text = "I inspected the items and confirmed the accepted quantity";

            this.btnBack.Location = new System.Drawing.Point(36, 382);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(190, 48);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.btnConfirmStockIn.Location = new System.Drawing.Point(384, 382);
            this.btnConfirmStockIn.Name = "btnConfirmStockIn";
            this.btnConfirmStockIn.Size = new System.Drawing.Size(220, 48);
            this.btnConfirmStockIn.TabIndex = 9;
            this.btnConfirmStockIn.Tag = "Primary";
            this.btnConfirmStockIn.Text = "Record stock in";
            this.btnConfirmStockIn.Click += new System.EventHandler(this.btnConfirmStockIn_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlCenterWrapper);
            this.Controls.Add(this.pnlHeader);
            this.Name = "StockInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock-In / Receiving";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCenterWrapper.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAcceptedQty)).EndInit();
            this.ResumeLayout(false);
        }
    }
}