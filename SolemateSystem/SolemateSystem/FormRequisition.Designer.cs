using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmRequisition
    {
        private System.ComponentModel.IContainer
            components = null;

        // Main panels
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlRequester;
        private Panel pnlDetails;
        private Panel pnlStock;
        private Panel pnlRemarks;
        private Panel pnlFooter;

        // Header labels
        private Label lblTitle;
        private Label lblSubtitle;

        // Requester information
        private Label lblRequesterTitle;
        private Label lblRequester;
        private Label lblRequesterValue;
        private Label lblRole;
        private Label lblRoleValue;
        private Label lblDate;
        private Label lblDateValue;
        private Label lblStatus;
        private Label lblStatusValue;

        // Requisition details
        private Label lblDetailsTitle;
        private Label lblItem;
        private Label lblQuantity;
        private Label lblReason;
        private Label lblCharacterCount;

        // Stock information
        private Label lblStockCaption;
        private Label lblStockValue;
        private Label lblUnitCaption;
        private Label lblUnitValue;
        private Label lblStockMessage;

        // Revision remarks
        private Label lblRemarksTitle;

        // Input controls
        private ComboBox cmbItem;
        private NumericUpDown nudQuantity;
        private TextBox txtReason;
        private TextBox txtRemarks;

        // Buttons
        private Button btnRefreshStock;
        private Button btnSubmit;
        private Button btnCancel;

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
            this.pnlHeader = new Panel();
            this.pnlBody = new Panel();
            this.pnlRequester = new Panel();
            this.pnlDetails = new Panel();
            this.pnlStock = new Panel();
            this.pnlRemarks = new Panel();
            this.pnlFooter = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblRequesterTitle = new Label();
            this.lblRequester = new Label();
            this.lblRequesterValue = new Label();
            this.lblRole = new Label();
            this.lblRoleValue = new Label();
            this.lblDate = new Label();
            this.lblDateValue = new Label();
            this.lblStatus = new Label();
            this.lblStatusValue = new Label();

            this.lblDetailsTitle = new Label();
            this.lblItem = new Label();
            this.lblQuantity = new Label();
            this.lblReason = new Label();
            this.lblCharacterCount = new Label();

            this.lblStockCaption = new Label();
            this.lblStockValue = new Label();
            this.lblUnitCaption = new Label();
            this.lblUnitValue = new Label();
            this.lblStockMessage = new Label();

            this.lblRemarksTitle = new Label();

            this.cmbItem = new ComboBox();
            this.nudQuantity = new NumericUpDown();
            this.txtReason = new TextBox();
            this.txtRemarks = new TextBox();

            this.btnRefreshStock = new Button();
            this.btnSubmit = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlRequester.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlStock.SuspendLayout();
            this.pnlRemarks.SuspendLayout();
            this.pnlFooter.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                this.nudQuantity).BeginInit();

            // ==========================================
            // HEADER PANEL
            // ==========================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 90;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "lblTitle",
                "New Requisition",
                20, 10, 600, 40,
                24, true);

            this.lblTitle.ForeColor =
                Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "lblSubtitle",
                "Submit an item request for administrator approval.",
                23, 52, 600, 28,
                10, false);

            this.lblSubtitle.ForeColor =
                Color.White;

            this.pnlHeader.Controls.AddRange(
                new Control[]
                {
                    this.lblTitle,
                    this.lblSubtitle
                });

            // ==========================================
            // SCROLLABLE BODY
            // ==========================================

            this.pnlBody.Name = "pnlBody";

            this.pnlBody.Dock = DockStyle.Fill;

            this.pnlBody.AutoScroll = true;

            this.pnlBody.BackColor =
                Color.FromArgb(245, 245, 245);

            // ==========================================
            // REQUESTER INFORMATION PANEL
            // ==========================================

            this.pnlRequester.Name =
                "pnlRequester";

            this.pnlRequester.Location =
                new Point(15, 15);

            this.pnlRequester.Size =
                new Size(610, 145);

            this.pnlRequester.BackColor =
                Color.White;

            this.pnlRequester.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblRequesterTitle,
                "lblRequesterTitle",
                "Requester Information",
                15, 8, 580, 28,
                14, true);

            // Requested by

            ConfigureLabel(
                this.lblRequester,
                "lblRequester",
                "Requested By",
                15, 43, 280, 20,
                9, false);

            this.lblRequester.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblRequesterValue,
                "lblRequesterValue",
                "System Staff",
                15, 65, 280, 25,
                11, true);

            // User role

            ConfigureLabel(
                this.lblRole,
                "lblRole",
                "Role",
                315, 43, 280, 20,
                9, false);

            this.lblRole.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblRoleValue,
                "lblRoleValue",
                "Staff",
                315, 65, 280, 25,
                11, true);

            // Request date

            ConfigureLabel(
                this.lblDate,
                "lblDate",
                "Request Date",
                15, 95, 280, 20,
                9, false);

            this.lblDate.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblDateValue,
                "lblDateValue",
                "-",
                15, 115, 280, 25,
                10, true);

            // Approval status

            ConfigureLabel(
                this.lblStatus,
                "lblStatus",
                "Approval Status",
                315, 95, 280, 20,
                9, false);

            this.lblStatus.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblStatusValue,
                "lblStatusValue",
                "Pending",
                315, 115, 280, 25,
                10, true);

            this.lblStatusValue.ForeColor =
                Color.DarkOrange;

            this.pnlRequester.Controls.AddRange(
                new Control[]
                {
                    this.lblRequesterTitle,
                    this.lblRequester,
                    this.lblRequesterValue,
                    this.lblRole,
                    this.lblRoleValue,
                    this.lblDate,
                    this.lblDateValue,
                    this.lblStatus,
                    this.lblStatusValue
                });

            // ==========================================
            // REQUISITION DETAILS PANEL
            // ==========================================

            this.pnlDetails.Name =
                "pnlDetails";

            this.pnlDetails.Location =
                new Point(15, 175);

            this.pnlDetails.Size =
                new Size(610, 460);

            this.pnlDetails.BackColor =
                Color.White;

            this.pnlDetails.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblDetailsTitle,
                "lblDetailsTitle",
                "Requisition Details",
                15, 10, 580, 30,
                14, true);

            // ==========================================
            // ITEM LABEL
            // ==========================================

            ConfigureLabel(
                this.lblItem,
                "lblItem",
                "Item Name",
                15, 48, 580, 25,
                10, true);

            // ==========================================
            // ITEM COMBOBOX
            // ==========================================

            this.cmbItem.Name = "cmbItem";

            this.cmbItem.Location =
                new Point(15, 75);

            this.cmbItem.Size =
                new Size(440, 32);

            this.cmbItem.Font =
                new Font("Segoe UI", 11);

            this.cmbItem.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbItem.TabIndex = 0;

            this.cmbItem.SelectedIndexChanged +=
                this.cmbItem_SelectedIndexChanged;

            // ==========================================
            // REFRESH STOCK BUTTON
            // ==========================================

            ConfigureButton(
                this.btnRefreshStock,
                "btnRefreshStock",
                "Refresh Stock",
                465, 73, 125, 32);

            this.btnRefreshStock.TabIndex = 1;

            this.btnRefreshStock.Click +=
                this.btnRefreshStock_Click;

            // ==========================================
            // STOCK INFORMATION PANEL
            // ==========================================

            this.pnlStock.Name =
                "pnlStock";

            this.pnlStock.Location =
                new Point(15, 120);

            this.pnlStock.Size =
                new Size(575, 75);

            this.pnlStock.BackColor =
                Color.FromArgb(245, 245, 245);

            ConfigureLabel(
                this.lblStockCaption,
                "lblStockCaption",
                "Available Stock",
                12, 8, 270, 22,
                9, false);

            this.lblStockCaption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblStockValue,
                "lblStockValue",
                "-",
                12, 30, 270, 38,
                20, true);

            this.lblStockValue.ForeColor =
                Color.DarkGreen;

            ConfigureLabel(
                this.lblUnitCaption,
                "lblUnitCaption",
                "Unit of Measure",
                300, 8, 260, 22,
                9, false);

            this.lblUnitCaption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblUnitValue,
                "lblUnitValue",
                "-",
                300, 30, 260, 38,
                18, true);

            this.pnlStock.Controls.AddRange(
                new Control[]
                {
                    this.lblStockCaption,
                    this.lblStockValue,
                    this.lblUnitCaption,
                    this.lblUnitValue
                });

            // ==========================================
            // QUANTITY LABEL
            // ==========================================

            ConfigureLabel(
                this.lblQuantity,
                "lblQuantity",
                "Requested Quantity",
                15, 205, 220, 25,
                10, true);

            // ==========================================
            // NUMERIC QUANTITY INPUT
            // ==========================================

            this.nudQuantity.Name =
                "nudQuantity";

            this.nudQuantity.Location =
                new Point(15, 232);

            this.nudQuantity.Size =
                new Size(180, 32);

            this.nudQuantity.Font =
                new Font("Segoe UI", 12);

            this.nudQuantity.Minimum = 1;

            this.nudQuantity.Maximum =
                int.MaxValue;

            this.nudQuantity.Value = 1;

            this.nudQuantity.ThousandsSeparator =
                true;

            this.nudQuantity.TabIndex = 2;

            this.nudQuantity.ValueChanged +=
                this.nudQuantity_ValueChanged;

            // ==========================================
            // STOCK AVAILABILITY MESSAGE
            // ==========================================

            ConfigureLabel(
                this.lblStockMessage,
                "lblStockMessage",
                "Select an inventory item.",
                215, 205, 375, 60,
                9, false);

            this.lblStockMessage.AutoSize = false;

            this.lblStockMessage.AutoEllipsis = false;

            this.lblStockMessage.Padding =
                new Padding(8, 5, 8, 5);

            this.lblStockMessage.TextAlign =
                ContentAlignment.MiddleLeft;

            this.lblStockMessage.BackColor =
                Color.FromArgb(245, 245, 245);

            this.lblStockMessage.ForeColor =
                Color.Gray;


            // ==========================================
            // REASON LABEL
            // ==========================================

            ConfigureLabel(
                this.lblReason,
                "lblReason",
                "Reason for Requisition",
                15, 270, 575, 25,
                10, true);

            // ==========================================
            // REASON TEXTBOX
            // ==========================================

            this.txtReason.Name =
                "txtReason";

            this.txtReason.Location =
                new Point(15, 297);

            this.txtReason.Size =
                new Size(575, 55);

            this.txtReason.Font =
                new Font("Segoe UI", 11);

            this.txtReason.Multiline = true;

            this.txtReason.ScrollBars =
                ScrollBars.Vertical;

            this.txtReason.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtReason.MaxLength = 255;

            this.txtReason.TabIndex = 3;

            this.txtReason.TextChanged +=
                this.txtReason_TextChanged;

            // ==========================================
            // CHARACTER COUNTER
            // ==========================================

            ConfigureLabel(
                this.lblCharacterCount,
                "lblCharacterCount",
                "0/255 characters",
                340, 355, 250, 20,
                9, false);

            this.lblCharacterCount.ForeColor =
                Color.Gray;

            this.lblCharacterCount.TextAlign =
                ContentAlignment.MiddleRight;

            // ==========================================
            // ADD REQUISITION CONTROLS
            // ==========================================

            this.pnlDetails.Controls.AddRange(
                new Control[]
            {
                this.lblDetailsTitle,
                this.lblItem,
                this.cmbItem,
                this.btnRefreshStock,
                this.pnlStock,
                this.lblQuantity,
                this.nudQuantity,
                this.lblStockMessage,
                this.lblReason,
                this.txtReason,
                this.lblCharacterCount
            });

            // Prevent other controls from covering the message.
            this.lblStockMessage.BringToFront();
            this.pnlRemarks.BringToFront();


            // ==========================================
            // REVISION REMARKS PANEL
            // ==========================================

            this.pnlRemarks.Name =
                "pnlRemarks";

            this.pnlRemarks.Location =
                new Point(15, 570);

            this.pnlRemarks.Size =
                new Size(610, 125);

            this.pnlRemarks.BackColor =
                Color.FromArgb(255, 240, 242);

            this.pnlRemarks.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlRemarks.Visible = false;

            ConfigureLabel(
                this.lblRemarksTitle,
                "lblRemarksTitle",
                "Administrator's Revision Remarks",
                15, 8, 575, 30,
                12, true);

            this.lblRemarksTitle.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.txtRemarks.Name =
                "txtRemarks";

            this.txtRemarks.Location =
                new Point(15, 45);

            this.txtRemarks.Size =
                new Size(575, 65);

            this.txtRemarks.Font =
                new Font("Segoe UI", 10);

            this.txtRemarks.Multiline = true;

            this.txtRemarks.ReadOnly = true;

            this.txtRemarks.ScrollBars =
                ScrollBars.Vertical;

            this.txtRemarks.BackColor =
                Color.White;

            this.txtRemarks.BorderStyle =
                BorderStyle.FixedSingle;

            this.pnlRemarks.Controls.AddRange(
                new Control[]
                {
                    this.lblRemarksTitle,
                    this.txtRemarks
                });

            // ==========================================
            // ADD BODY PANELS
            // ==========================================

            this.pnlBody.Controls.AddRange(
                new Control[]
                {
                    this.pnlRequester,
                    this.pnlDetails,
                    this.pnlRemarks
                });

            // ==========================================
            // FOOTER PANEL
            // ==========================================

            this.pnlFooter.Name =
                "pnlFooter";

            this.pnlFooter.Dock =
                DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor =
                Color.White;

            // ==========================================
            // CANCEL BUTTON
            // ==========================================

            ConfigureButton(
                this.btnCancel,
                "btnCancel",
                "Cancel",
                15, 12, 180, 42);

            this.btnCancel.BackColor =
                Color.White;

            this.btnCancel.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.btnCancel.FlatAppearance.BorderSize =
                1;

            this.btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(200, 16, 46);

            this.btnCancel.FlatAppearance
                .MouseOverBackColor =
                Color.FromArgb(255, 240, 242);

            this.btnCancel.TabIndex = 5;

            this.btnCancel.Click +=
                this.btnCancel_Click;

            // ==========================================
            // SUBMIT BUTTON
            // ==========================================

            ConfigureButton(
                this.btnSubmit,
                "btnSubmit",
                "Submit Requisition",
                385, 12, 240, 42);

            this.btnSubmit.TabIndex = 4;

            this.btnSubmit.Click +=
                this.btnSubmit_Click;

            this.pnlFooter.Controls.AddRange(
                new Control[]
                {
                    this.btnCancel,
                    this.btnSubmit
                });

            // ==========================================
            // MAIN FORM SETTINGS
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(660, 680);

            this.BackColor =
                Color.White;

            this.Font =
                new Font("Segoe UI", 9);

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmRequisition";

            this.Text =
                "Solemate Management System - " +
                "New Requisition";

            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmRequisition_Load;

            ((System.ComponentModel.ISupportInitialize)
                this.nudQuantity).EndInit();

            this.pnlFooter.ResumeLayout(false);
            this.pnlRemarks.ResumeLayout(false);
            this.pnlStock.ResumeLayout(false);
            this.pnlDetails.ResumeLayout(false);
            this.pnlRequester.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        // ==========================================
        // LABEL DESIGN HELPER
        // ==========================================

        private void ConfigureLabel(
            Label label,
            string name,
            string text,
            int x,
            int y,
            int width,
            int height,
            int fontSize,
            bool bold)
        {
            label.Name = name;

            label.Text = text;

            label.Location =
                new Point(x, y);

            label.Size =
                new Size(width, height);

            label.Font =
                new Font(
                    "Segoe UI",
                    fontSize,
                    bold
                    ? FontStyle.Bold
                    : FontStyle.Regular);

            label.ForeColor =
                Color.FromArgb(37, 37, 37);
        }

        // ==========================================
        // BUTTON DESIGN HELPER
        // ==========================================

        private void ConfigureButton(
            Button button,
            string name,
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            button.Name = name;

            button.Text = text;

            button.Location =
                new Point(x, y);

            button.Size =
                new Size(width, height);

            button.BackColor =
                Color.FromArgb(200, 16, 46);

            button.ForeColor =
                Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderSize =
                0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(163, 13, 37);

            button.Cursor =
                Cursors.Hand;

            button.UseVisualStyleBackColor =
                false;
        }
    }
}