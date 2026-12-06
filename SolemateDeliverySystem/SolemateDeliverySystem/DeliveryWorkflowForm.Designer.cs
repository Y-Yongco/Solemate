namespace SolemateDeliverySystem
{
    partial class DeliveryWorkflowForm
    {
        private global::System.ComponentModel.IContainer components = null;
        private global::System.Windows.Forms.Panel pnlHeader;
        private global::System.Windows.Forms.Label lblTitle;
        private global::System.Windows.Forms.Panel pnlMain;
        private global::System.Windows.Forms.Panel pnlShipmentCard;
        private global::System.Windows.Forms.Label lblShipmentCardTitle;
        private global::System.Windows.Forms.Label lblReceivingNo;
        private global::System.Windows.Forms.TextBox txtReceivingNo;
        private global::System.Windows.Forms.Button btnGenerateDoc;
        private global::System.Windows.Forms.Label lblSourceType;
        private global::System.Windows.Forms.ComboBox cboSourceType;
        private global::System.Windows.Forms.Label lblDateReceived;
        private global::System.Windows.Forms.DateTimePicker dtpDateReceived;
        private global::System.Windows.Forms.Label lblPO;
        private global::System.Windows.Forms.ComboBox cboPurchaseOrder;
        private global::System.Windows.Forms.Label lblReq;
        private global::System.Windows.Forms.ComboBox cboRequisition;
        private global::System.Windows.Forms.Label lblSupplier;
        private global::System.Windows.Forms.ComboBox cboSupplier;
        private global::System.Windows.Forms.Label lblDriver;
        private global::System.Windows.Forms.ComboBox cboDriver;
        private global::System.Windows.Forms.Button btnDispatchInTransit;
        private global::System.Windows.Forms.Label lblExisting;
        private global::System.Windows.Forms.ComboBox cboExistingDeliveries;
        private global::System.Windows.Forms.Button btnLoadSelectedDelivery;
        private global::System.Windows.Forms.Panel pnlInspectCard;
        private global::System.Windows.Forms.Label lblInspectCardTitle;
        private global::System.Windows.Forms.Label lblItem;
        private global::System.Windows.Forms.ComboBox cboItem;
        private global::System.Windows.Forms.Label lblStockVerify;
        private global::System.Windows.Forms.Label lblExpected;
        private global::System.Windows.Forms.NumericUpDown numQtyExpected;
        private global::System.Windows.Forms.Label lblAccepted;
        private global::System.Windows.Forms.NumericUpDown numQtyAccepted;
        private global::System.Windows.Forms.Label lblRejectedShort;
        private global::System.Windows.Forms.NumericUpDown numQtyRejectedShort;
        private global::System.Windows.Forms.Label lblCondition;
        private global::System.Windows.Forms.ComboBox cboCondition;
        private global::System.Windows.Forms.CheckBox chkCompleteAcceptable;
        private global::System.Windows.Forms.Label lblNotes;
        private global::System.Windows.Forms.TextBox txtVarianceNotes;
        private global::System.Windows.Forms.Button btnProcessInspection;
        private global::System.Windows.Forms.Button btnOpenAdminFinalize;
        private global::System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new global::System.Windows.Forms.Panel();
            this.lblTitle = new global::System.Windows.Forms.Label();
            this.pnlMain = new global::System.Windows.Forms.Panel();
            this.pnlShipmentCard = new global::System.Windows.Forms.Panel();
            this.lblShipmentCardTitle = new global::System.Windows.Forms.Label();
            this.lblReceivingNo = new global::System.Windows.Forms.Label();
            this.txtReceivingNo = new global::System.Windows.Forms.TextBox();
            this.btnGenerateDoc = new global::System.Windows.Forms.Button();
            this.lblSourceType = new global::System.Windows.Forms.Label();
            this.cboSourceType = new global::System.Windows.Forms.ComboBox();
            this.lblDateReceived = new global::System.Windows.Forms.Label();
            this.dtpDateReceived = new global::System.Windows.Forms.DateTimePicker();
            this.lblPO = new global::System.Windows.Forms.Label();
            this.cboPurchaseOrder = new global::System.Windows.Forms.ComboBox();
            this.lblReq = new global::System.Windows.Forms.Label();
            this.cboRequisition = new global::System.Windows.Forms.ComboBox();
            this.lblSupplier = new global::System.Windows.Forms.Label();
            this.cboSupplier = new global::System.Windows.Forms.ComboBox();
            this.lblDriver = new global::System.Windows.Forms.Label();
            this.cboDriver = new global::System.Windows.Forms.ComboBox();
            this.btnDispatchInTransit = new global::System.Windows.Forms.Button();
            this.lblExisting = new global::System.Windows.Forms.Label();
            this.cboExistingDeliveries = new global::System.Windows.Forms.ComboBox();
            this.btnLoadSelectedDelivery = new global::System.Windows.Forms.Button();
            this.pnlInspectCard = new global::System.Windows.Forms.Panel();
            this.lblInspectCardTitle = new global::System.Windows.Forms.Label();
            this.lblItem = new global::System.Windows.Forms.Label();
            this.cboItem = new global::System.Windows.Forms.ComboBox();
            this.lblStockVerify = new global::System.Windows.Forms.Label();
            this.lblExpected = new global::System.Windows.Forms.Label();
            this.numQtyExpected = new global::System.Windows.Forms.NumericUpDown();
            this.lblAccepted = new global::System.Windows.Forms.Label();
            this.numQtyAccepted = new global::System.Windows.Forms.NumericUpDown();
            this.lblRejectedShort = new global::System.Windows.Forms.Label();
            this.numQtyRejectedShort = new global::System.Windows.Forms.NumericUpDown();
            this.lblCondition = new global::System.Windows.Forms.Label();
            this.cboCondition = new global::System.Windows.Forms.ComboBox();
            this.chkCompleteAcceptable = new global::System.Windows.Forms.CheckBox();
            this.lblNotes = new global::System.Windows.Forms.Label();
            this.txtVarianceNotes = new global::System.Windows.Forms.TextBox();
            this.btnProcessInspection = new global::System.Windows.Forms.Button();
            this.btnOpenAdminFinalize = new global::System.Windows.Forms.Button();
            this.btnClose = new global::System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlShipmentCard.SuspendLayout();
            this.pnlInspectCard.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyExpected)).BeginInit();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyAccepted)).BeginInit();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyRejectedShort)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Dock = global::System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new global::System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new global::System.Drawing.Size(1280, 72);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new global::System.Drawing.Font("Segoe UI", 16F, global::System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = global::System.Drawing.Color.White;
            this.lblTitle.Location = new global::System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new global::System.Drawing.Size(430, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Delivery Dispatch, Receiving & Inspection";

            this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new global::System.Drawing.Point(0, 72);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new global::System.Drawing.Size(1280, 648);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Controls.Add(this.pnlInspectCard);
            this.pnlMain.Controls.Add(this.pnlShipmentCard);

            this.pnlShipmentCard.Location = new global::System.Drawing.Point(24, 18);
            this.pnlShipmentCard.Name = "pnlShipmentCard";
            this.pnlShipmentCard.Size = new global::System.Drawing.Size(600, 608);
            this.pnlShipmentCard.TabIndex = 0;
            this.pnlShipmentCard.Tag = "Card";
            this.pnlShipmentCard.Controls.Add(this.btnLoadSelectedDelivery);
            this.pnlShipmentCard.Controls.Add(this.cboExistingDeliveries);
            this.pnlShipmentCard.Controls.Add(this.lblExisting);
            this.pnlShipmentCard.Controls.Add(this.btnDispatchInTransit);
            this.pnlShipmentCard.Controls.Add(this.cboDriver);
            this.pnlShipmentCard.Controls.Add(this.lblDriver);
            this.pnlShipmentCard.Controls.Add(this.cboSupplier);
            this.pnlShipmentCard.Controls.Add(this.lblSupplier);
            this.pnlShipmentCard.Controls.Add(this.cboRequisition);
            this.pnlShipmentCard.Controls.Add(this.lblReq);
            this.pnlShipmentCard.Controls.Add(this.cboPurchaseOrder);
            this.pnlShipmentCard.Controls.Add(this.lblPO);
            this.pnlShipmentCard.Controls.Add(this.dtpDateReceived);
            this.pnlShipmentCard.Controls.Add(this.lblDateReceived);
            this.pnlShipmentCard.Controls.Add(this.cboSourceType);
            this.pnlShipmentCard.Controls.Add(this.lblSourceType);
            this.pnlShipmentCard.Controls.Add(this.btnGenerateDoc);
            this.pnlShipmentCard.Controls.Add(this.txtReceivingNo);
            this.pnlShipmentCard.Controls.Add(this.lblReceivingNo);
            this.pnlShipmentCard.Controls.Add(this.lblShipmentCardTitle);

            this.lblShipmentCardTitle.AutoSize = true;
            this.lblShipmentCardTitle.Font = new global::System.Drawing.Font("Segoe UI", 13F, global::System.Drawing.FontStyle.Bold);
            this.lblShipmentCardTitle.ForeColor = global::System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblShipmentCardTitle.Location = new global::System.Drawing.Point(20, 16);
            this.lblShipmentCardTitle.Name = "lblShipmentCardTitle";
            this.lblShipmentCardTitle.Size = new global::System.Drawing.Size(350, 23);
            this.lblShipmentCardTitle.TabIndex = 0;
            this.lblShipmentCardTitle.Text = "1. Receiving Doc & Dispatch (In Transit)";

            this.lblReceivingNo.AutoSize = true;
            this.lblReceivingNo.Location = new global::System.Drawing.Point(20, 52);
            this.lblReceivingNo.Name = "lblReceivingNo";
            this.lblReceivingNo.Size = new global::System.Drawing.Size(130, 19);
            this.lblReceivingNo.TabIndex = 1;
            this.lblReceivingNo.Text = "Receiving Reference:";

            this.txtReceivingNo.Location = new global::System.Drawing.Point(20, 76);
            this.txtReceivingNo.Name = "txtReceivingNo";
            this.txtReceivingNo.Size = new global::System.Drawing.Size(370, 25);
            this.txtReceivingNo.TabIndex = 2;

            this.btnGenerateDoc.Location = new global::System.Drawing.Point(400, 72);
            this.btnGenerateDoc.Name = "btnGenerateDoc";
            this.btnGenerateDoc.Size = new global::System.Drawing.Size(180, 32);
            this.btnGenerateDoc.TabIndex = 3;
            this.btnGenerateDoc.Text = "Auto-Generate Ref";
            this.btnGenerateDoc.Click += new global::System.EventHandler(this.btnGenerateDoc_Click);

            this.lblSourceType.AutoSize = true;
            this.lblSourceType.Location = new global::System.Drawing.Point(20, 114);
            this.lblSourceType.Name = "lblSourceType";
            this.lblSourceType.Size = new global::System.Drawing.Size(85, 19);
            this.lblSourceType.TabIndex = 4;
            this.lblSourceType.Text = "Source Type:";

            this.cboSourceType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceType.Location = new global::System.Drawing.Point(20, 138);
            this.cboSourceType.Name = "cboSourceType";
            this.cboSourceType.Size = new global::System.Drawing.Size(265, 28);
            this.cboSourceType.TabIndex = 5;

            this.lblDateReceived.AutoSize = true;
            this.lblDateReceived.Location = new global::System.Drawing.Point(305, 114);
            this.lblDateReceived.Name = "lblDateReceived";
            this.lblDateReceived.Size = new global::System.Drawing.Size(105, 19);
            this.lblDateReceived.TabIndex = 6;
            this.lblDateReceived.Text = "Delivery Date:";

            this.dtpDateReceived.Format = global::System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateReceived.Location = new global::System.Drawing.Point(305, 138);
            this.dtpDateReceived.Name = "dtpDateReceived";
            this.dtpDateReceived.Size = new global::System.Drawing.Size(275, 25);
            this.dtpDateReceived.TabIndex = 7;

            this.lblPO.AutoSize = true;
            this.lblPO.Location = new global::System.Drawing.Point(20, 178);
            this.lblPO.Name = "lblPO";
            this.lblPO.Size = new global::System.Drawing.Size(120, 19);
            this.lblPO.TabIndex = 8;
            this.lblPO.Text = "Purchase Order:";

            this.cboPurchaseOrder.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPurchaseOrder.Location = new global::System.Drawing.Point(20, 202);
            this.cboPurchaseOrder.Name = "cboPurchaseOrder";
            this.cboPurchaseOrder.Size = new global::System.Drawing.Size(265, 28);
            this.cboPurchaseOrder.TabIndex = 9;

            this.lblReq.AutoSize = true;
            this.lblReq.Location = new global::System.Drawing.Point(305, 178);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new global::System.Drawing.Size(95, 19);
            this.lblReq.TabIndex = 10;
            this.lblReq.Text = "Requisition:";

            this.cboRequisition.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequisition.Location = new global::System.Drawing.Point(305, 202);
            this.cboRequisition.Name = "cboRequisition";
            this.cboRequisition.Size = new global::System.Drawing.Size(275, 28);
            this.cboRequisition.TabIndex = 11;

            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new global::System.Drawing.Point(20, 242);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new global::System.Drawing.Size(70, 19);
            this.lblSupplier.TabIndex = 12;
            this.lblSupplier.Text = "Supplier:";

            this.cboSupplier.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.Location = new global::System.Drawing.Point(20, 266);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new global::System.Drawing.Size(265, 28);
            this.cboSupplier.TabIndex = 13;

            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new global::System.Drawing.Point(305, 242);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new global::System.Drawing.Size(60, 19);
            this.lblDriver.TabIndex = 14;
            this.lblDriver.Text = "Driver:";

            this.cboDriver.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.Location = new global::System.Drawing.Point(305, 266);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.Size = new global::System.Drawing.Size(275, 28);
            this.cboDriver.TabIndex = 15;

            this.btnDispatchInTransit.Location = new global::System.Drawing.Point(20, 312);
            this.btnDispatchInTransit.Name = "btnDispatchInTransit";
            this.btnDispatchInTransit.Size = new global::System.Drawing.Size(560, 42);
            this.btnDispatchInTransit.TabIndex = 16;
            this.btnDispatchInTransit.Tag = "Primary";
            this.btnDispatchInTransit.Text = "Dispatch / Release Items & Set Status to In Transit";
            this.btnDispatchInTransit.Click += new global::System.EventHandler(this.btnDispatchInTransit_Click);

            this.lblExisting.AutoSize = true;
            this.lblExisting.Location = new global::System.Drawing.Point(20, 384);
            this.lblExisting.Name = "lblExisting";
            this.lblExisting.Size = new global::System.Drawing.Size(220, 19);
            this.lblExisting.TabIndex = 17;
            this.lblExisting.Text = "Or Select Existing Delivery to Receive:";

            this.cboExistingDeliveries.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboExistingDeliveries.Location = new global::System.Drawing.Point(20, 410);
            this.cboExistingDeliveries.Name = "cboExistingDeliveries";
            this.cboExistingDeliveries.Size = new global::System.Drawing.Size(370, 28);
            this.cboExistingDeliveries.TabIndex = 18;

            this.btnLoadSelectedDelivery.Location = new global::System.Drawing.Point(400, 408);
            this.btnLoadSelectedDelivery.Name = "btnLoadSelectedDelivery";
            this.btnLoadSelectedDelivery.Size = new global::System.Drawing.Size(180, 34);
            this.btnLoadSelectedDelivery.TabIndex = 19;
            this.btnLoadSelectedDelivery.Text = "Load Delivery";
            this.btnLoadSelectedDelivery.Click += new global::System.EventHandler(this.btnLoadSelectedDelivery_Click);

            this.pnlInspectCard.Location = new global::System.Drawing.Point(644, 18);
            this.pnlInspectCard.Name = "pnlInspectCard";
            this.pnlInspectCard.Size = new global::System.Drawing.Size(612, 608);
            this.pnlInspectCard.TabIndex = 1;
            this.pnlInspectCard.Tag = "Card";
            this.pnlInspectCard.Controls.Add(this.btnClose);
            this.pnlInspectCard.Controls.Add(this.btnOpenAdminFinalize);
            this.pnlInspectCard.Controls.Add(this.btnProcessInspection);
            this.pnlInspectCard.Controls.Add(this.txtVarianceNotes);
            this.pnlInspectCard.Controls.Add(this.lblNotes);
            this.pnlInspectCard.Controls.Add(this.chkCompleteAcceptable);
            this.pnlInspectCard.Controls.Add(this.cboCondition);
            this.pnlInspectCard.Controls.Add(this.lblCondition);
            this.pnlInspectCard.Controls.Add(this.numQtyRejectedShort);
            this.pnlInspectCard.Controls.Add(this.lblRejectedShort);
            this.pnlInspectCard.Controls.Add(this.numQtyAccepted);
            this.pnlInspectCard.Controls.Add(this.lblAccepted);
            this.pnlInspectCard.Controls.Add(this.numQtyExpected);
            this.pnlInspectCard.Controls.Add(this.lblExpected);
            this.pnlInspectCard.Controls.Add(this.lblStockVerify);
            this.pnlInspectCard.Controls.Add(this.cboItem);
            this.pnlInspectCard.Controls.Add(this.lblItem);
            this.pnlInspectCard.Controls.Add(this.lblInspectCardTitle);

            this.lblInspectCardTitle.AutoSize = true;
            this.lblInspectCardTitle.Font = new global::System.Drawing.Font("Segoe UI", 13F, global::System.Drawing.FontStyle.Bold);
            this.lblInspectCardTitle.ForeColor = global::System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblInspectCardTitle.Location = new global::System.Drawing.Point(20, 16);
            this.lblInspectCardTitle.Name = "lblInspectCardTitle";
            this.lblInspectCardTitle.Size = new global::System.Drawing.Size(340, 23);
            this.lblInspectCardTitle.TabIndex = 0;
            this.lblInspectCardTitle.Text = "2. Receive Shipment, Inspect & Confirm Qty";

            this.lblItem.AutoSize = true;
            this.lblItem.Location = new global::System.Drawing.Point(20, 52);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new global::System.Drawing.Size(45, 19);
            this.lblItem.TabIndex = 1;
            this.lblItem.Text = "Item:";

            this.cboItem.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItem.Location = new global::System.Drawing.Point(20, 76);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new global::System.Drawing.Size(572, 28);
            this.cboItem.TabIndex = 2;
            this.cboItem.SelectedIndexChanged += new global::System.EventHandler(this.cboItem_SelectedIndexChanged);

            this.lblStockVerify.AutoSize = true;
            this.lblStockVerify.Font = new global::System.Drawing.Font("Segoe UI", 9.5F, global::System.Drawing.FontStyle.Bold);
            this.lblStockVerify.Location = new global::System.Drawing.Point(20, 112);
            this.lblStockVerify.Name = "lblStockVerify";
            this.lblStockVerify.Size = new global::System.Drawing.Size(320, 17);
            this.lblStockVerify.TabIndex = 3;
            this.lblStockVerify.Text = "Stock Verification: Checking availability...";

            this.lblExpected.AutoSize = true;
            this.lblExpected.Location = new global::System.Drawing.Point(20, 146);
            this.lblExpected.Name = "lblExpected";
            this.lblExpected.Size = new global::System.Drawing.Size(110, 19);
            this.lblExpected.TabIndex = 4;
            this.lblExpected.Text = "Expected Qty:";

            this.numQtyExpected.Location = new global::System.Drawing.Point(20, 170);
            this.numQtyExpected.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQtyExpected.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQtyExpected.Name = "numQtyExpected";
            this.numQtyExpected.Size = new global::System.Drawing.Size(175, 25);
            this.numQtyExpected.TabIndex = 5;
            this.numQtyExpected.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQtyExpected.ValueChanged += new global::System.EventHandler(this.numQtyExpected_ValueChanged);

            this.lblAccepted.AutoSize = true;
            this.lblAccepted.Location = new global::System.Drawing.Point(218, 146);
            this.lblAccepted.Name = "lblAccepted";
            this.lblAccepted.Size = new global::System.Drawing.Size(110, 19);
            this.lblAccepted.TabIndex = 6;
            this.lblAccepted.Text = "Accepted Qty:";

            this.numQtyAccepted.Location = new global::System.Drawing.Point(218, 170);
            this.numQtyAccepted.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQtyAccepted.Name = "numQtyAccepted";
            this.numQtyAccepted.Size = new global::System.Drawing.Size(175, 25);
            this.numQtyAccepted.TabIndex = 7;

            this.lblRejectedShort.AutoSize = true;
            this.lblRejectedShort.Location = new global::System.Drawing.Point(416, 146);
            this.lblRejectedShort.Name = "lblRejectedShort";
            this.lblRejectedShort.Size = new global::System.Drawing.Size(130, 19);
            this.lblRejectedShort.TabIndex = 8;
            this.lblRejectedShort.Text = "Rejected / Short:";

            this.numQtyRejectedShort.Location = new global::System.Drawing.Point(416, 170);
            this.numQtyRejectedShort.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numQtyRejectedShort.Name = "numQtyRejectedShort";
            this.numQtyRejectedShort.Size = new global::System.Drawing.Size(176, 25);
            this.numQtyRejectedShort.TabIndex = 9;

            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new global::System.Drawing.Point(20, 212);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new global::System.Drawing.Size(130, 19);
            this.lblCondition.TabIndex = 10;
            this.lblCondition.Text = "Condition Status:";

            this.cboCondition.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCondition.Location = new global::System.Drawing.Point(20, 236);
            this.cboCondition.Name = "cboCondition";
            this.cboCondition.Size = new global::System.Drawing.Size(220, 28);
            this.cboCondition.TabIndex = 11;

            this.chkCompleteAcceptable.AutoSize = true;
            this.chkCompleteAcceptable.Checked = true;
            this.chkCompleteAcceptable.CheckState = global::System.Windows.Forms.CheckState.Checked;
            this.chkCompleteAcceptable.Location = new global::System.Drawing.Point(260, 240);
            this.chkCompleteAcceptable.Name = "chkCompleteAcceptable";
            this.chkCompleteAcceptable.Size = new global::System.Drawing.Size(330, 23);
            this.chkCompleteAcceptable.TabIndex = 12;
            this.chkCompleteAcceptable.Text = "Delivery is complete and in acceptable condition";

            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new global::System.Drawing.Point(20, 282);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new global::System.Drawing.Size(190, 19);
            this.lblNotes.TabIndex = 13;
            this.lblNotes.Text = "Inspection / Variance Notes:";

            this.txtVarianceNotes.Location = new global::System.Drawing.Point(20, 306);
            this.txtVarianceNotes.Name = "txtVarianceNotes";
            this.txtVarianceNotes.Size = new global::System.Drawing.Size(572, 25);
            this.txtVarianceNotes.TabIndex = 14;

            this.btnProcessInspection.Location = new global::System.Drawing.Point(20, 354);
            this.btnProcessInspection.Name = "btnProcessInspection";
            this.btnProcessInspection.Size = new global::System.Drawing.Size(572, 44);
            this.btnProcessInspection.TabIndex = 15;
            this.btnProcessInspection.Tag = "Primary";
            this.btnProcessInspection.Text = "Confirm Inspection & Post Accepted Qty";
            this.btnProcessInspection.Click += new global::System.EventHandler(this.btnProcessInspection_Click);

            this.btnOpenAdminFinalize.Location = new global::System.Drawing.Point(20, 536);
            this.btnOpenAdminFinalize.Name = "btnOpenAdminFinalize";
            this.btnOpenAdminFinalize.Size = new global::System.Drawing.Size(340, 44);
            this.btnOpenAdminFinalize.TabIndex = 16;
            this.btnOpenAdminFinalize.Text = "Go to Admin Finalization / Closing";
            this.btnOpenAdminFinalize.Click += new global::System.EventHandler(this.btnOpenAdminFinalize_Click);

            this.btnClose.Location = new global::System.Drawing.Point(392, 536);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new global::System.Drawing.Size(200, 44);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "Back to Dashboard";
            this.btnClose.Click += new global::System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Name = "DeliveryWorkflowForm";
            this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delivery Dispatch, Receiving & Inspection";
            this.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlShipmentCard.ResumeLayout(false);
            this.pnlShipmentCard.PerformLayout();
            this.pnlInspectCard.ResumeLayout(false);
            this.pnlInspectCard.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyExpected)).EndInit();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyAccepted)).EndInit();
            ((global::System.ComponentModel.ISupportInitialize)(this.numQtyRejectedShort)).EndInit();
            this.ResumeLayout(false);
        }
    }
}