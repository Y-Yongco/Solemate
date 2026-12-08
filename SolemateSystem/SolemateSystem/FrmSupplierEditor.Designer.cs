using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmSupplierEditor
    {
        private TextBox txtName, txtAddress, txtContact;
        private Label lblTitle, lblError;
        private void InitializeComponent()
        {
            SuspendLayout(); Theme.Setup(this, "Add supplier", 540, 450); StartPosition = FormStartPosition.CenterParent;
            lblTitle = Theme.Label("Add supplier", 20, 14, 490, 36, 18, true); lblTitle.ForeColor = Theme.Red;
            var hint = Theme.Label("Supplier ID is assigned automatically. Only the name is required.", 20, 52, 490, 32, 10, false); hint.ForeColor = Theme.Muted;
            var nameLabel = Theme.Label("Supplier name (required)", 20, 88, 490, 24, 10, true);
            txtName = Theme.TextBox(20, 114, 490); txtName.MaxLength = 120;
            var addressLabel = Theme.Label("Address (optional)", 20, 156, 490, 24, 10, true);
            txtAddress = Theme.TextBox(20, 182, 490); txtAddress.Multiline = true; txtAddress.Height = 60; txtAddress.MaxLength = 255; txtAddress.ScrollBars = ScrollBars.Vertical;
            var contactLabel = Theme.Label("Contact information (optional)", 20, 252, 490, 24, 10, true);
            txtContact = Theme.TextBox(20, 278, 490); txtContact.MaxLength = 120;
            lblError = Theme.Label("", 20, 320, 490, 65, 10, false); lblError.ForeColor = Theme.DarkRed;
            var save = Theme.Button("Save supplier", 240, 395, 140, 38); var cancel = Theme.SecondaryButton("Cancel", 390, 395, 120, 38);
            save.Click += SaveSupplier; cancel.DialogResult = DialogResult.Cancel; AcceptButton = save; CancelButton = cancel;
            Controls.AddRange(new Control[] { lblTitle, hint, nameLabel, txtName, addressLabel, txtAddress, contactLabel, txtContact, lblError, save, cancel });
            ResumeLayout(false); PerformLayout();
        }
    }
}
