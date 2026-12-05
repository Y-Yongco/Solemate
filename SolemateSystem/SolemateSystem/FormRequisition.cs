using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace SolemateSystem
{
    public partial class FrmRequisition : Form
    {
        private readonly SessionUser currentUser;

        private readonly bool isRevision;

        private readonly int requisitionId;

        private readonly int originalItemId;

        private readonly int originalQuantity;

        private readonly string originalReason;

        private readonly string revisionRemarks;

        private bool loadingItems;

        // ==========================================
        // DESIGNER CONSTRUCTOR
        // ==========================================

        public FrmRequisition()
        {
            InitializeComponent();
        }

        // ==========================================
        // NEW REQUISITION CONSTRUCTOR
        // ==========================================

        public FrmRequisition(SessionUser user)
            : this()
        {
            if (user == null || user.Role != "Staff")
            {
                throw new UnauthorizedAccessException(
                    "Only Staff accounts can submit requisitions.");
            }

            currentUser = user;

            isRevision = false;
        }

        // ==========================================
        // REVISION CONSTRUCTOR
        // ==========================================

        public FrmRequisition(
            SessionUser user,
            int requestId,
            int itemId,
            int quantity,
            string reason,
            string remarks)
            : this(user)
        {
            isRevision = true;

            requisitionId = requestId;

            originalItemId = itemId;

            originalQuantity = quantity;

            originalReason = reason;

            revisionRemarks = remarks;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmRequisition_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            try
            {
                lblRequesterValue.Text =
                    currentUser.FullName;

                lblRoleValue.Text =
                    currentUser.Role;

                lblDateValue.Text =
                    DateTime.Now.ToString(
                        "MMMM dd, yyyy");

                lblStatusValue.Text =
                    "Pending";

                LoadInventoryItems();

                if (isRevision)
                {
                    ConfigureRevisionMode();
                }

                UpdateStockInformation();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);

                btnSubmit.Enabled = false;
            }
        }

        // ==========================================
        // LOAD INVENTORY ITEMS
        // ==========================================

        private void LoadInventoryItems()
        {
            loadingItems = true;

            try
            {
                var inventory =
                    Database.GetInventory();

                cmbItem.DataSource = null;

                cmbItem.DisplayMember =
                    "ItemName";

                cmbItem.ValueMember =
                    "ItemId";

                cmbItem.DataSource =
                    inventory;

                cmbItem.SelectedIndex = -1;

                if (inventory.Count == 0)
                {
                    lblStockValue.Text = "0";

                    lblUnitValue.Text = "-";

                    lblStockMessage.Text =
                        "No inventory items are registered.";

                    lblStockMessage.ForeColor =
                        Theme.Red;

                    btnSubmit.Enabled = false;
                }
                else
                {
                    btnSubmit.Enabled = true;
                }
            }
            finally
            {
                loadingItems = false;
            }
        }

        // ==========================================
        // CONFIGURE REVISION MODE
        // ==========================================

        private void ConfigureRevisionMode()
        {
            this.Text =
                "Solemate Management System - " +
                "Revise Requisition";

            lblTitle.Text =
                "Revise Requisition";

            lblSubtitle.Text =
                "Update and resubmit your returned request.";

            btnSubmit.Text =
                "Resubmit Requisition";

            lblStatusValue.Text =
                "For Revision";

            lblStatusValue.ForeColor =
                Theme.Red;

            cmbItem.SelectedValue =
                originalItemId;

            decimal quantity =
                originalQuantity;

            if (quantity < nudQuantity.Minimum)
            {
                quantity = nudQuantity.Minimum;
            }

            if (quantity > nudQuantity.Maximum)
            {
                quantity = nudQuantity.Maximum;
            }

            nudQuantity.Value = quantity;

            txtReason.Text =
                originalReason ?? "";

            pnlRemarks.Visible = true;
            pnlRemarks.BringToFront();

            txtRemarks.Text =
                string.IsNullOrWhiteSpace(
                    revisionRemarks)
                    ? "No remarks provided."
                    : revisionRemarks;
        }

        // ==========================================
        // GET SELECTED INVENTORY ITEM
        // ==========================================

        private Item GetSelectedItem()
        {
            return cmbItem.SelectedItem as Item;
        }

        // ==========================================
        // UPDATE STOCK INFORMATION
        // ==========================================

        private void UpdateStockInformation()
        {
            if (loadingItems)
                return;

            Item selectedItem =
                GetSelectedItem();

            if (selectedItem == null)
            {
                lblStockValue.Text = "-";

                lblUnitValue.Text = "-";

                lblStockMessage.Text =
                    "Select an inventory item.";

                lblStockMessage.ForeColor =
                    Color.Gray;

                return;
            }

            lblStockValue.Text =
                selectedItem.CurrentStockQty
                .ToString();

            lblUnitValue.Text =
                selectedItem.UnitOfMeasure;

            int requestedQuantity =
                Convert.ToInt32(
                    nudQuantity.Value);

            int availableStock =
                selectedItem.CurrentStockQty;

            // Stock information is advisory.
            // Insufficient stock does not prevent
            // submission of a requisition.

            if (availableStock < requestedQuantity)
            {
                lblStockValue.ForeColor =
                    Theme.Red;

                lblStockMessage.ForeColor =
                    Theme.Red;

                lblStockMessage.Text =
                    "Insufficient stock. You may still " +
                    "submit this request for possible restocking.";
            }
            else
            {
                lblStockValue.ForeColor =
                    Color.DarkGreen;

                lblStockMessage.ForeColor =
                    Color.DarkGreen;

                lblStockMessage.Text =
                    "Sufficient stock is currently available. " +
                    "Administrator approval is still required.";
            }
        }

        // ==========================================
        // ITEM SELECTION CHANGED
        // ==========================================

        private void cmbItem_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UpdateStockInformation();
        }

        // ==========================================
        // QUANTITY CHANGED
        // ==========================================

        private void nudQuantity_ValueChanged(
            object sender, EventArgs e)
        {
            UpdateStockInformation();
        }

        // ==========================================
        // REASON CHARACTER COUNTER
        // ==========================================

        private void txtReason_TextChanged(
            object sender, EventArgs e)
        {
            lblCharacterCount.Text =
                txtReason.Text.Length +
                "/255 characters";
        }

        // ==========================================
        // REFRESH INVENTORY
        // ==========================================

        private void btnRefreshStock_Click(
            object sender, EventArgs e)
        {
            try
            {
                Item selectedItem =
                    GetSelectedItem();

                int previousItemId =
                    selectedItem == null
                    ? 0
                    : selectedItem.ItemId;

                LoadInventoryItems();

                if (previousItemId > 0)
                {
                    cmbItem.SelectedValue =
                        previousItemId;
                }

                UpdateStockInformation();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // ==========================================
        // INPUT VALIDATION
        // ==========================================

        private void ValidateRequisition()
        {
            if (GetSelectedItem() == null)
            {
                throw new Exception(
                    "Please select an inventory item.");
            }

            if (nudQuantity.Value <= 0)
            {
                throw new Exception(
                    "Requested quantity must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(
                txtReason.Text))
            {
                throw new Exception(
                    "Please provide a reason for the requisition.");
            }

            if (txtReason.Text.Trim().Length > 255)
            {
                throw new Exception(
                    "Reason cannot exceed 255 characters.");
            }
        }

        // ==========================================
        // SUBMIT REQUISITION
        // ==========================================

        private void btnSubmit_Click(
            object sender, EventArgs e)
        {
            try
            {
                ValidateRequisition();

                Item selectedItem =
                    GetSelectedItem();

                int quantity =
                    Convert.ToInt32(
                        nudQuantity.Value);

                string reason =
                    txtReason.Text.Trim();

                string confirmation =
                    "Please confirm your requisition.\n\n" +

                    "Requested by: " +
                    currentUser.FullName + "\n" +

                    "Item: " +
                    selectedItem.ItemName + "\n" +

                    "Quantity: " +
                    quantity + " " +
                    selectedItem.UnitOfMeasure + "\n" +

                    "Reason: " +
                    reason + "\n\n" +

                    "This request will be sent to the " +
                    "Administrator for approval.";

                DialogResult result =
                    MessageBox.Show(
                        confirmation,
                        "Confirm Requisition",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Prevent repeated submissions.

                btnSubmit.Enabled = false;

                Cursor = Cursors.WaitCursor;

                if (isRevision)
                {
                    Database.ReviseRequisition(
                        currentUser,
                        requisitionId,
                        selectedItem.ItemId,
                        quantity,
                        reason);
                }
                else
                {
                    Database.CreateRequisition(
                        currentUser,
                        selectedItem.ItemId,
                        quantity,
                        reason);
                }

                MessageBox.Show(
                    isRevision
                    ? "Requisition revised and resubmitted " +
                      "successfully."
                    : "Requisition submitted successfully.\n\n" +
                      "The Administrator has been notified.",

                    "Requisition Successful",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Information);

                this.DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;

                if (!IsDisposed)
                {
                    btnSubmit.Enabled =
                        GetSelectedItem() != null;
                }
            }
        }

        // ==========================================
        // CANCEL REQUISITION
        // ==========================================

        private void btnCancel_Click(
            object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(
                txtReason.Text))
            {
                DialogResult result =
                    MessageBox.Show(
                        "Cancel this requisition?\n\n" +
                        "Unsaved changes will be discarded.",

                        "Confirm Cancel",

                        MessageBoxButtons.YesNo,

                        MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            this.DialogResult =
                DialogResult.Cancel;

            Close();
        }

        // ==========================================
        // ERROR MESSAGE
        // ==========================================

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Requisition Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
