using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmRequisitionReview : Form
    {
        private readonly SessionUser currentUser;

        private readonly int requisitionId;

        private int itemId;

        private int requestedQuantity;

        private int availableStock;

        private bool canReview;

        // ==========================================
        // DESIGNER CONSTRUCTOR
        // ==========================================

        public FrmRequisitionReview()
        {
            InitializeComponent();
        }

        // ==========================================
        // ADMIN REVIEW CONSTRUCTOR
        // ==========================================

        public FrmRequisitionReview(
            SessionUser user,
            int requestId)
            : this()
        {
            if (user == null || user.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }

            currentUser = user;

            requisitionId = requestId;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmRequisitionReview_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            Execute(() => LoadRequisition());
        }

        // ==========================================
        // ERROR HANDLING
        // ==========================================

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Requisition Review",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOAD REQUISITION INFORMATION
        // ==========================================

        private void LoadRequisition()
        {
            canReview = false;

            UpdateActionButtons();

            DataTable requests =
                Database.GetRequests(currentUser);

            DataRow request = requests.Rows
                .Cast<DataRow>()
                .FirstOrDefault(row =>
                    Convert.ToInt32(row["ID"])
                    == requisitionId);

            if (request == null)
            {
                throw new Exception(
                    "The selected requisition was not found.");
            }

            itemId =
                Convert.ToInt32(request["ItemId"]);

            requestedQuantity =
                Convert.ToInt32(request["Quantity"]);

            string approvalStatus =
                Convert.ToString(request["Approval"]);

            string fulfillmentStatus =
                Convert.ToString(request["Fulfillment"]);

            lblReferenceValue.Text =
                Convert.ToString(request["Reference"]);

            lblRequesterValue.Text =
                Convert.ToString(request["Requester"]);

            lblItemValue.Text =
                Convert.ToString(request["Item"]);

            lblQuantityValue.Text =
                requestedQuantity.ToString();

            lblDateValue.Text =
                Convert.ToDateTime(request["RequestDate"])
                .ToString("MMM dd, yyyy hh:mm tt");

            lblApprovalValue.Text =
                approvalStatus == "ReturnedForRevision"
                ? "For Revision"
                : approvalStatus;

            lblFulfillmentValue.Text =
                fulfillmentStatus;

            txtReason.Text =
                Convert.ToString(request["Reason"]);

            txtRemarks.Text =
                Convert.ToString(request["Remarks"]);

            lblApprovalValue.ForeColor =
                approvalStatus == "Approved"
                ? Color.DarkGreen
                : approvalStatus == "Pending"
                    ? Color.DarkOrange
                    : Theme.Red;

            LoadStockInformation();

            canReview =
                approvalStatus == "Pending";

            if (!canReview)
            {
                lblReviewMessage.Text =
                    "This requisition has already been reviewed.";

                lblReviewMessage.ForeColor =
                    Color.Gray;
            }

            UpdateActionButtons();
        }

        // ==========================================
        // LOAD CURRENT STOCK INFORMATION
        // ==========================================

        private void LoadStockInformation()
        {
            var inventory =
                Database.GetInventory();

            Item item = inventory.FirstOrDefault(
                x => x.ItemId == itemId);

            if (item == null)
            {
                throw new Exception(
                    "The requested inventory item was not found.");
            }

            availableStock =
                item.CurrentStockQty;

            lblStockValue.Text =
                availableStock.ToString();

            lblRequestedValue.Text =
                requestedQuantity.ToString();

            lblQuantityValue.Text =
                requestedQuantity + " " +
                item.UnitOfMeasure;

            if (availableStock >= requestedQuantity)
            {
                lblStockValue.ForeColor =
                    Color.DarkGreen;

                lblStockMessage.ForeColor =
                    Color.DarkGreen;

                lblStockMessage.BackColor =
                    Color.FromArgb(232, 245, 233);

                lblStockMessage.Text =
                    "Sufficient stock is currently available. " +
                    "Approval will record the release and " +
                    "deduct the requested quantity.";
            }
            else
            {
                int shortage =
                    requestedQuantity - availableStock;

                lblStockValue.ForeColor =
                    Theme.Red;

                lblStockMessage.ForeColor =
                    Theme.Red;

                lblStockMessage.BackColor =
                    Color.FromArgb(255, 240, 242);

                lblStockMessage.Text =
                    "Insufficient stock. Shortage: " +
                    shortage + " " +
                    item.UnitOfMeasure +
                    ". Approval will initiate restocking.";
            }
        }

        // ==========================================
        // ENABLE OR DISABLE REVIEW ACTIONS
        // ==========================================

        private void UpdateActionButtons()
        {
            btnApprove.Enabled = canReview;

            btnReturn.Enabled = canReview;

            txtRemarks.ReadOnly = !canReview;

            btnRefreshStock.Enabled = canReview;
        }

        // ==========================================
        // VALIDATE ADMIN REMARKS
        // ==========================================

        private string ValidateRemarks(
            bool required)
        {
            string remarks =
                txtRemarks.Text.Trim();

            if (required &&
                string.IsNullOrWhiteSpace(remarks))
            {
                throw new Exception(
                    "Please provide remarks explaining " +
                    "why the requisition is being " +
                    "returned for revision.");
            }

            if (remarks.Length > 255)
            {
                throw new Exception(
                    "Remarks cannot exceed 255 characters.");
            }

            return remarks;
        }

        // ==========================================
        // APPROVE REQUISITION
        // ==========================================

        private void btnApprove_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (!canReview)
                {
                    throw new Exception(
                        "This requisition cannot be reviewed.");
                }

                string remarks =
                    ValidateRemarks(false);

                LoadStockInformation();

                string message =
                    "Approve this requisition?\n\n" +

                    "Reference: " +
                    lblReferenceValue.Text + "\n" +

                    "Item: " +
                    lblItemValue.Text + "\n" +

                    "Requested quantity: " +
                    requestedQuantity + "\n" +

                    "Available stock: " +
                    availableStock + "\n\n" +

                    "The system will recheck inventory " +
                    "and automatically process the " +
                    "appropriate fulfillment action.";

                if (availableStock >= requestedQuantity)
                {
                    message +=
                        "\n\nIf stock is still sufficient, " +
                        "approval will record the items " +
                        "as released and deduct inventory.";
                }
                else
                {
                    message +=
                        "\n\nIf stock is still insufficient, " +
                        "the system will initiate restocking.";
                }

                DialogResult result =
                    MessageBox.Show(
                        message,
                        "Confirm Approval",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                ProcessDecision(true, remarks);
            });
        }

        // ==========================================
        // RETURN REQUISITION FOR REVISION
        // ==========================================

        private void btnReturn_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (!canReview)
                {
                    throw new Exception(
                        "This requisition cannot be reviewed.");
                }

                string remarks =
                    ValidateRemarks(true);

                DialogResult result =
                    MessageBox.Show(
                        "Return this requisition for revision?" +
                        "\n\nThe Staff requester will receive " +
                        "your remarks and may revise and " +
                        "resubmit the request.",

                        "Confirm Return for Revision",

                        MessageBoxButtons.YesNo,

                        MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                ProcessDecision(false, remarks);
            });
        }

        // ==========================================
        // PROCESS ADMIN DECISION
        // ==========================================

        private void ProcessDecision(
            bool approved,
            string remarks)
        {
            canReview = false;

            UpdateActionButtons();

            Cursor = Cursors.WaitCursor;

            bool saved = false;

            try
            {
                Database.ReviewRequisition(
                    currentUser,
                    requisitionId,
                    approved,
                    remarks);

                saved = true;
            }
            finally
            {
                Cursor = Cursors.Default;

                if (!saved)
                {
                    // Reload the request in case another
                    // administrator already reviewed it.

                    try
                    {
                        LoadRequisition();
                    }
                    catch
                    {
                        canReview = false;
                        UpdateActionButtons();
                    }
                }
            }

            string successMessage;

            if (!approved)
            {
                successMessage =
                    "Requisition returned for revision.\n\n" +
                    "The Staff requester has been notified.";
            }
            else
            {
                successMessage =
                    "Requisition approved successfully.\n\n" +
                    "The inventory decision has been processed.";

                // Read the actual saved result rather than
                // relying on the previous stock preview.

                try
                {
                    DataTable requests =
                        Database.GetRequests(currentUser);

                    DataRow request = requests.Rows
                        .Cast<DataRow>()
                        .FirstOrDefault(row =>
                            Convert.ToInt32(row["ID"])
                            == requisitionId);

                    if (request != null)
                    {
                        string fulfillment =
                            Convert.ToString(
                                request["Fulfillment"]);

                        if (fulfillment == "Completed")
                        {
                            successMessage =
                                "Requisition approved successfully." +
                                "\n\nStock was sufficient. " +
                                "The release has been recorded " +
                                "and inventory updated.";
                        }
                        else if (fulfillment == "PendingRestock")
                        {
                            successMessage =
                                "Requisition approved successfully." +
                                "\n\nStock was insufficient. " +
                                "A restock request has been " +
                                "automatically generated.";
                        }
                    }
                }
                catch
                {
                    successMessage +=
                        "\n\nRefresh the dashboard to verify " +
                        "the latest fulfillment status.";
                }
            }

            MessageBox.Show(
                successMessage,
                "Requisition Processed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult =
                DialogResult.OK;

            Close();
        }

        // ==========================================
        // REFRESH STOCK
        // ==========================================

        private void btnRefreshStock_Click(
            object sender, EventArgs e)
        {
            Execute(() => LoadStockInformation());
        }

        // ==========================================
        // REMARKS CHARACTER COUNTER
        // ==========================================

        private void txtRemarks_TextChanged(
            object sender, EventArgs e)
        {
            lblCharacterCount.Text =
                txtRemarks.Text.Length +
                "/255 characters";
        }

        // ==========================================
        // CANCEL REVIEW
        // ==========================================

        private void btnCancel_Click(
            object sender, EventArgs e)
        {
            this.DialogResult =
                DialogResult.Cancel;

            Close();
        }
    }
}
