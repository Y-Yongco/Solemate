using System.Drawing;
using System.Windows.Forms;

namespace SolematePurchasing.Forms
{
    partial class RfDocumentDialog
    {
        private Label heading, hint, reasonLabel,
            kindLabel, pickerLabel, qtyLabel,
            summary, error;

        private TextBox reason;

        private ComboBox picker, kind;

        private NumericUpDown qty;

        private Button add, remove, save, submit, close;

        private DataGridView grid;

        private FlowLayoutPanel entry;

        private TableLayoutPanel layout, reasonPanel;

        private void InitializeComponent()
        {
            // =========================================
            // FORM PROPERTIES
            // =========================================

            Text = "Solemate document";

            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(1080, 660);

            MinimumSize = new Size(820, 520);

            Font = new Font("Segoe UI", 10);

            BackColor = Color.FromArgb(247, 248, 250);

            AutoScaleMode = AutoScaleMode.Font;

            // =========================================
            // MAIN LAYOUT
            // =========================================

            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8,
                Padding = new Padding(18, 14, 18, 12)
            };

            foreach (int h in new[] { 58, 58, 45, 50 })
            {
                layout.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, h));
            }

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            // =========================================
            // HEADER
            // =========================================

            heading = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Ui.Red,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 19, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };

            layout.Controls.Add(heading, 0, 0);

            // =========================================
            // REQUEST TYPE PANEL
            // =========================================

            var hintPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Padding = new Padding(0, 5, 0, 4)
            };

            hintPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            hintPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.AutoSize));

            hintPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.AutoSize));

            hint = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(75, 85, 99)
            };

            kindLabel = new Label
            {
                Text = "Request type",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };

            kind = new ComboBox
            {
                Anchor = AnchorStyles.Right,
                Width = 155,
                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                AutoCompleteMode =
                    AutoCompleteMode.None,

                AutoCompleteSource =
                    AutoCompleteSource.None,

                AccessibleName = "Request type"
            };

            kind.Items.AddRange(new object[]
            {
                "Purchase",
                "StockIssue"
            });

            hintPanel.Controls.Add(hint, 0, 0);

            hintPanel.Controls.Add(kindLabel, 1, 0);

            hintPanel.Controls.Add(kind, 2, 0);

            layout.Controls.Add(hintPanel, 0, 1);

            // =========================================
            // REQUISITION PURPOSE / REASON
            // =========================================

            reasonPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(0, 4, 0, 3)
            };

            reasonPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 135));

            reasonPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            reasonLabel = new Label
            {
                Text = "Purpose / reason *",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            reason = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 255,
                AccessibleName = "Purpose or reason"
            };

            reasonPanel.Controls.Add(reasonLabel, 0, 0);

            reasonPanel.Controls.Add(reason, 1, 0);

            layout.Controls.Add(reasonPanel, 0, 2);

            // =========================================
            // PRODUCT ENTRY PANEL
            // =========================================

            entry = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 5, 0, 4)
            };

            pickerLabel = new Label
            {
                Text = "Product",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            // =========================================
            // PRODUCT COMBOBOX - FIXED
            // =========================================

            picker = new ComboBox
            {
                Width = 270,

                Margin = new Padding(3, 5, 10, 3),

                AccessibleName = "Inventory product"
            };

            // IMPORTANT:
            // Assign the properties in this exact order.

            picker.AutoCompleteMode =
                AutoCompleteMode.None;

            picker.DropDownStyle =
                ComboBoxStyle.DropDownList;

            picker.AutoCompleteSource =
                AutoCompleteSource.ListItems;

            picker.AutoCompleteMode =
                AutoCompleteMode.SuggestAppend;

            // =========================================
            // QUANTITY
            // =========================================

            qtyLabel = new Label
            {
                Text = "Qty",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            qty = new NumericUpDown
            {
                Minimum = 1,
                Maximum = int.MaxValue,
                Value = 1,
                Width = 75,
                Margin = new Padding(3, 5, 10, 3),
                AccessibleName = "Quantity"
            };

            // =========================================
            // PRODUCT ACTION BUTTONS
            // =========================================

            add = RfWorkspace.MakeButton(
                "+ Add product", false);

            remove = RfWorkspace.MakeButton(
                "Remove line", false);

            entry.Controls.AddRange(new Control[]
            {
                pickerLabel,
                picker,
                qtyLabel,
                qty,
                add,
                remove
            });

            layout.Controls.Add(entry, 0, 3);

            // =========================================
            // REQUISITION ITEMS GRID
            // =========================================

            grid = RfWorkspace.Grid();

            grid.ReadOnly = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            grid.EditMode =
                DataGridViewEditMode.EditOnKeystrokeOrF2;

            layout.Controls.Add(grid, 0, 4);

            // =========================================
            // SUMMARY LABEL
            // =========================================

            summary = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 43, 52)
            };

            layout.Controls.Add(summary, 0, 5);

            // =========================================
            // VALIDATION ERROR LABEL
            // =========================================

            error = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(170, 20, 44),
                AutoEllipsis = false,
                AccessibleName = "Validation message"
            };

            layout.Controls.Add(error, 0, 6);

            // =========================================
            // BOTTOM ACTION BUTTONS
            // =========================================

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };

            close = RfWorkspace.MakeButton(
                "Close", false);

            close.CausesValidation = false;

            save = RfWorkspace.MakeButton(
                "Save draft", false);

            submit = RfWorkspace.MakeButton(
                "Submit RF", true);

            buttons.Controls.AddRange(new Control[]
            {
                submit,
                save,
                close
            });

            layout.Controls.Add(buttons, 0, 7);

            // =========================================
            // ATTACH MAIN LAYOUT
            // =========================================

            Controls.Add(layout);

            CancelButton = close;
        }
    }
}