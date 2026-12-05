using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmRequisitionReview
    {
        private System.ComponentModel.IContainer
            components = null;

        // Main panels
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlRequest;
        private Panel pnlStock;
        private Panel pnlRemarks;
        private Panel pnlFooter;

        // Header labels
        private Label lblTitle;
        private Label lblSubtitle;

        // Request information labels
        private Label lblRequestTitle;
        private Label lblReference;
        private Label lblReferenceValue;
        private Label lblRequester;
        private Label lblRequesterValue;
        private Label lblItem;
        private Label lblItemValue;
        private Label lblQuantity;
        private Label lblQuantityValue;
        private Label lblDate;
        private Label lblDateValue;
        private Label lblApproval;
        private Label lblApprovalValue;
        private Label lblFulfillment;
        private Label lblFulfillmentValue;
        private Label lblReason;

        // Stock information labels
        private Label lblStockTitle;
        private Label lblStockCaption;
        private Label lblStockValue;
        private Label lblRequestedCaption;
        private Label lblRequestedValue;
        private Label lblStockMessage;

        // Remarks labels
        private Label lblRemarksTitle;
        private Label lblRemarksHint;
        private Label lblCharacterCount;
        private Label lblReviewMessage;

        // Textboxes
        private TextBox txtReason;
        private TextBox txtRemarks;

        // Buttons
        private Button btnRefreshStock;
        private Button btnApprove;
        private Button btnReturn;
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
            this.pnlRequest = new Panel();
            this.pnlStock = new Panel();
            this.pnlRemarks = new Panel();
            this.pnlFooter = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.lblRequestTitle = new Label();
            this.lblReference = new Label();
            this.lblReferenceValue = new Label();
            this.lblRequester = new Label();
            this.lblRequesterValue = new Label();
            this.lblItem = new Label();
            this.lblItemValue = new Label();
            this.lblQuantity = new Label();
            this.lblQuantityValue = new Label();
            this.lblDate = new Label();
            this.lblDateValue = new Label();
            this.lblApproval = new Label();
            this.lblApprovalValue = new Label();
            this.lblFulfillment = new Label();
            this.lblFulfillmentValue = new Label();
            this.lblReason = new Label();

            this.lblStockTitle = new Label();
            this.lblStockCaption = new Label();
            this.lblStockValue = new Label();
            this.lblRequestedCaption = new Label();
            this.lblRequestedValue = new Label();
            this.lblStockMessage = new Label();

            this.lblRemarksTitle = new Label();
            this.lblRemarksHint = new Label();
            this.lblCharacterCount = new Label();
            this.lblReviewMessage = new Label();

            this.txtReason = new TextBox();
            this.txtRemarks = new TextBox();

            this.btnRefreshStock = new Button();
            this.btnApprove = new Button();
            this.btnReturn = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlRequest.SuspendLayout();
            this.pnlStock.SuspendLayout();
            this.pnlRemarks.SuspendLayout();
            this.pnlFooter.SuspendLayout();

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
                "Requisition Review",
                20, 10, 700, 40,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "lblSubtitle",
                "Review and process staff requisitions.",
                23, 53, 700, 25,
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

            this.pnlBody.AutoScrollMinSize =
                new Size(740, 780);

            // ==========================================
            // REQUEST INFORMATION PANEL
            // ==========================================

            this.pnlRequest.Name = "pnlRequest";

            this.pnlRequest.Location =
                new Point(15, 15);

            this.pnlRequest.Size =
                new Size(710, 325);

            this.pnlRequest.BackColor =
                Color.White;

            this.pnlRequest.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblRequestTitle,
                "lblRequestTitle",
                "Request Information",
                15, 8, 680, 30,
                14, true);

            // ==========================================
            // REFERENCE NUMBER
            // ==========================================

            ConfigureLabel(
                this.lblReference,
                "lblReference",
                "Reference Number",
                15, 45, 330, 20,
                9, false);

            this.lblReference.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblReferenceValue,
                "lblReferenceValue",
                "-",
                15, 65, 680, 25,
                10, true);

            // ==========================================
            // REQUESTER
            // ==========================================

            ConfigureLabel(
                this.lblRequester,
                "lblRequester",
                "Requested By",
                15, 95, 330, 20,
                9, false);

            this.lblRequester.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblRequesterValue,
                "lblRequesterValue",
                "-",
                15, 115, 330, 25,
                11, true);

            // ==========================================
            // REQUEST DATE
            // ==========================================

            ConfigureLabel(
                this.lblDate,
                "lblDate",
                "Request Date",
                365, 95, 330, 20,
                9, false);

            this.lblDate.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblDateValue,
                "lblDateValue",
                "-",
                365, 115, 330, 25,
                10, true);

            // ==========================================
            // ITEM NAME
            // ==========================================

            ConfigureLabel(
                this.lblItem,
                "lblItem",
                "Item Name",
                15, 145, 330, 20,
                9, false);

            this.lblItem.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblItemValue,
                "lblItemValue",
                "-",
                15, 165, 330, 25,
                11, true);

            // ==========================================
            // REQUESTED QUANTITY
            // ==========================================

            ConfigureLabel(
                this.lblQuantity,
                "lblQuantity",
                "Requested Quantity",
                365, 145, 330, 20,
                9, false);

            this.lblQuantity.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblQuantityValue,
                "lblQuantityValue",
                "-",
                365, 165, 330, 25,
                11, true);

            // ==========================================
            // APPROVAL STATUS
            // ==========================================

            ConfigureLabel(
                this.lblApproval,
                "lblApproval",
                "Approval Status",
                15, 195, 330, 20,
                9, false);

            this.lblApproval.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblApprovalValue,
                "lblApprovalValue",
                "Pending",
                15, 215, 330, 25,
                11, true);

            this.lblApprovalValue.ForeColor =
                Color.DarkOrange;

            // ==========================================
            // FULFILLMENT STATUS
            // ==========================================

            ConfigureLabel(
                this.lblFulfillment,
                "lblFulfillment",
                "Fulfillment Status",
                365, 195, 330, 20,
                9, false);

            this.lblFulfillment.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblFulfillmentValue,
                "lblFulfillmentValue",
                "Open",
                365, 215, 330, 25,
                11, true);

            // ==========================================
            // REQUEST REASON
            // ==========================================

            ConfigureLabel(
                this.lblReason,
                "lblReason",
                "Reason for Requisition",
                15, 245, 680, 22,
                10, true);

            this.txtReason.Name = "txtReason";

            this.txtReason.Location =
                new Point(15, 270);

            this.txtReason.Size =
                new Size(675, 40);

            this.txtReason.Multiline = true;

            this.txtReason.ReadOnly = true;

            this.txtReason.ScrollBars =
                ScrollBars.Vertical;

            this.txtReason.BackColor =
                Color.FromArgb(248, 248, 248);

            this.txtReason.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtReason.Font =
                new Font("Segoe UI", 10);

            this.pnlRequest.Controls.AddRange(
                new Control[]
                {
                    this.lblRequestTitle,
                    this.lblReference,
                    this.lblReferenceValue,
                    this.lblRequester,
                    this.lblRequesterValue,
                    this.lblDate,
                    this.lblDateValue,
                    this.lblItem,
                    this.lblItemValue,
                    this.lblQuantity,
                    this.lblQuantityValue,
                    this.lblApproval,
                    this.lblApprovalValue,
                    this.lblFulfillment,
                    this.lblFulfillmentValue,
                    this.lblReason,
                    this.txtReason
                });

            // ==========================================
            // INVENTORY STOCK PANEL
            // ==========================================

            this.pnlStock.Name = "pnlStock";

            this.pnlStock.Location =
                new Point(15, 355);

            this.pnlStock.Size =
                new Size(710, 190);

            this.pnlStock.BackColor =
                Color.White;

            this.pnlStock.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblStockTitle,
                "lblStockTitle",
                "Inventory Availability",
                15, 10, 500, 30,
                14, true);

            ConfigureButton(
                this.btnRefreshStock,
                "btnRefreshStock",
                "Refresh Stock",
                550, 10, 140, 32);

            this.btnRefreshStock.Click +=
                this.btnRefreshStock_Click;

            // Available stock

            ConfigureLabel(
                this.lblStockCaption,
                "lblStockCaption",
                "Available Stock",
                15, 48, 330, 22,
                10, false);

            this.lblStockCaption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblStockValue,
                "lblStockValue",
                "-",
                15, 70, 330, 42,
                24, true);

            this.lblStockValue.ForeColor =
                Color.DarkGreen;

            // Requested quantity

            ConfigureLabel(
                this.lblRequestedCaption,
                "lblRequestedCaption",
                "Requested Quantity",
                365, 48, 330, 22,
                10, false);

            this.lblRequestedCaption.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblRequestedValue,
                "lblRequestedValue",
                "-",
                365, 70, 330, 42,
                24, true);

            // ==========================================
            // STOCK AVAILABILITY MESSAGE
            // ==========================================

            ConfigureLabel(
                this.lblStockMessage,
                "lblStockMessage",
                "Checking inventory availability...",
                15, 120, 675, 55,
                10, false);

            this.lblStockMessage.AutoSize = false;

            this.lblStockMessage.AutoEllipsis = false;

            this.lblStockMessage.Padding =
                new Padding(10, 5, 10, 5);

            this.lblStockMessage.TextAlign =
                ContentAlignment.MiddleLeft;

            this.lblStockMessage.BackColor =
                Color.FromArgb(245, 245, 245);

            this.pnlStock.Controls.AddRange(
                new Control[]
                {
                    this.lblStockTitle,
                    this.btnRefreshStock,
                    this.lblStockCaption,
                    this.lblStockValue,
                    this.lblRequestedCaption,
                    this.lblRequestedValue,
                    this.lblStockMessage
                });

            this.lblStockMessage.BringToFront();

            // ==========================================
            // ADMIN REMARKS PANEL
            // ==========================================

            this.pnlRemarks.Name = "pnlRemarks";

            this.pnlRemarks.Location =
                new Point(15, 560);

            this.pnlRemarks.Size =
                new Size(710, 200);

            this.pnlRemarks.BackColor =
                Color.White;

            this.pnlRemarks.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblRemarksTitle,
                "lblRemarksTitle",
                "Administrator Remarks",
                15, 10, 680, 30,
                14, true);

            ConfigureLabel(
                this.lblRemarksHint,
                "lblRemarksHint",
                "Remarks are required when returning " +
                "a requisition for revision.",
                15, 42, 675, 30,
                10, false);

            this.lblRemarksHint.ForeColor =
                Color.Gray;

            this.txtRemarks.Name = "txtRemarks";

            this.txtRemarks.Location =
                new Point(15, 78);

            this.txtRemarks.Size =
                new Size(675, 65);

            this.txtRemarks.Multiline = true;

            this.txtRemarks.ScrollBars =
                ScrollBars.Vertical;

            this.txtRemarks.MaxLength = 255;

            this.txtRemarks.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtRemarks.Font =
                new Font("Segoe UI", 11);

            this.txtRemarks.ReadOnly = true;

            this.txtRemarks.TextChanged +=
                this.txtRemarks_TextChanged;

            ConfigureLabel(
                this.lblCharacterCount,
                "lblCharacterCount",
                "0/255 characters",
                440, 145, 250, 20,
                9, false);

            this.lblCharacterCount.ForeColor =
                Color.Gray;

            this.lblCharacterCount.TextAlign =
                ContentAlignment.MiddleRight;

            ConfigureLabel(
                this.lblReviewMessage,
                "lblReviewMessage",
                "Select an approval decision below.",
                15, 168, 675, 25,
                9, false);

            this.lblReviewMessage.ForeColor =
                Color.Gray;

            this.pnlRemarks.Controls.AddRange(
                new Control[]
                {
                    this.lblRemarksTitle,
                    this.lblRemarksHint,
                    this.txtRemarks,
                    this.lblCharacterCount,
                    this.lblReviewMessage
                });

            // ==========================================
            // ADD BODY PANELS
            // ==========================================

            this.pnlBody.Controls.AddRange(
                new Control[]
                {
                    this.pnlRequest,
                    this.pnlStock,
                    this.pnlRemarks
                });

            // ==========================================
            // FOOTER PANEL
            // ==========================================

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 65;

            this.pnlFooter.BackColor = Color.White;

            // ==========================================
            // CANCEL BUTTON
            // ==========================================

            ConfigureButton(
                this.btnCancel,
                "btnCancel",
                "Cancel",
                15, 12, 125, 42);

            this.btnCancel.BackColor = Color.White;

            this.btnCancel.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.btnCancel.FlatAppearance.BorderSize = 1;

            this.btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(200, 16, 46);

            this.btnCancel.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 240, 242);

            this.btnCancel.Click +=
                this.btnCancel_Click;

            // ==========================================
            // RETURN FOR REVISION BUTTON
            // ==========================================

            ConfigureButton(
                this.btnReturn,
                "btnReturn",
                "Return for Revision",
                275, 12, 220, 42);

            this.btnReturn.BackColor = Color.White;

            this.btnReturn.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.btnReturn.FlatAppearance.BorderSize = 1;

            this.btnReturn.FlatAppearance.BorderColor =
                Color.FromArgb(200, 16, 46);

            this.btnReturn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 240, 242);

            this.btnReturn.Enabled = false;

            this.btnReturn.Click +=
                this.btnReturn_Click;

            // ==========================================
            // APPROVE BUTTON
            // ==========================================

            ConfigureButton(
                this.btnApprove,
                "btnApprove",
                "Approve Request",
                505, 12, 230, 42);

            this.btnApprove.Enabled = false;

            this.btnApprove.Click +=
                this.btnApprove_Click;

            this.pnlFooter.Controls.AddRange(
                new Control[]
                {
                    this.btnCancel,
                    this.btnReturn,
                    this.btnApprove
                });

            // ==========================================
            // MAIN FORM SETTINGS
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(760, 700);

            this.BackColor = Color.White;

            this.Font =
                new Font("Segoe UI", 9);

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.Name = "FrmRequisitionReview";

            this.Text =
                "Solemate Management System - " +
                "Requisition Review";

            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmRequisitionReview_Load;

            this.pnlFooter.ResumeLayout(false);
            this.pnlRemarks.ResumeLayout(false);
            this.pnlStock.ResumeLayout(false);
            this.pnlRequest.ResumeLayout(false);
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

            label.AutoSize = false;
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

            button.ForeColor = Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(163, 13, 37);

            button.Cursor = Cursors.Hand;

            button.UseVisualStyleBackColor = false;
        }
    }
}
