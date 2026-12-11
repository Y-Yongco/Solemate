using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmItemEditor
    {
        private TextBox txtName;
        private ComboBox cmbUnit;
        private NumericUpDown numCost, numThreshold;
        private Label lblTitle, lblStock, lblError;
        private void InitializeComponent()
        {
            SuspendLayout();
            Theme.Setup(this, "Add item", 540, 460);
            StartPosition = FormStartPosition.CenterParent;
            lblTitle = Theme.Label("Add inventory item", 20, 14, 490, 36, 18, true);
            lblTitle.ForeColor = Theme.Red;
            var nameLabel = Theme.Label("Item name (required)", 20, 62, 490, 24, 10, true);
            txtName = Theme.TextBox(20, 88, 490);
            txtName.MaxLength = 120;
            var unitLabel = Theme.Label("Unit of measure (required)", 20, 130, 490, 24, 10, true);
            cmbUnit = new ComboBox { Location = new Point(20, 156), Width = 490,
                DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Unit of measure" };
            var costLabel = Theme.Label("Default unit cost (PHP)", 20, 200, 235, 24, 10, true);
            var thresholdLabel = Theme.Label("Reorder level", 280, 200, 230, 24, 10, true);
            numCost = new NumericUpDown { Location = new Point(20, 226), Width = 230, DecimalPlaces = 2, Maximum = 9999999999.99m, ThousandsSeparator = true };
            numThreshold = new NumericUpDown { Location = new Point(280, 226), Width = 230, Maximum = int.MaxValue, ThousandsSeparator = true };
            lblStock = Theme.Label("Starting stock: 0 (use Stock In to add quantities)", 20, 272, 490, 28, 10, false);
            lblStock.ForeColor = Theme.Muted;
            lblError = Theme.Label("", 20, 308, 490, 78, 10, false);
            lblError.ForeColor = Theme.DarkRed;
            var save = Theme.Button("Save item", 260, 400, 120, 38);
            var cancel = Theme.SecondaryButton("Cancel", 390, 400, 120, 38);
            save.Click += SaveItem;
            cancel.DialogResult = DialogResult.Cancel;
            AcceptButton = save;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { lblTitle, nameLabel, txtName, unitLabel, cmbUnit, costLabel, thresholdLabel,
                numCost, numThreshold, lblStock, lblError, save, cancel });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
