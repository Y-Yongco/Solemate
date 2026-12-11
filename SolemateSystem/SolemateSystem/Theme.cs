using System;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    public static class Theme
    {
        // ==========================================
        // SOLEMATE COLOR PALETTE
        // ==========================================

        public static readonly Color Red =
            Color.FromArgb(200, 16, 46);

        public static readonly Color DarkRed =
            Color.FromArgb(163, 13, 37);

        public static readonly Color White =
            Color.White;

        public static readonly Color Background =
            Color.FromArgb(245, 245, 245);

        public static readonly Color SoftRed =
            Color.FromArgb(255, 240, 242);

        public static readonly Color Text =
            Color.FromArgb(37, 37, 37);

        public static readonly Color Muted =
            Color.FromArgb(110, 110, 110);

        // ==========================================
        // FORM DESIGN
        // ==========================================

        public static void Setup(
            Form form,
            string title,
            int width,
            int height)
        {
            form.Text = title;

            form.ClientSize =
                new Size(width, height);

            form.StartPosition =
                FormStartPosition.CenterScreen;

            form.BackColor = White;

            form.Font =
                new Font("Segoe UI", 10);

            form.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            form.MaximizeBox = false;

            form.AutoScaleMode =
                AutoScaleMode.Font;
        }

        // ==========================================
        // LABEL DESIGN
        // ==========================================

        public static Label Label(
            string text,
            int x,
            int y,
            int width,
            int height,
            int fontSize,
            bool bold)
        {
            return new Label
            {
                Text = text,

                Location = new Point(x, y),

                Size = new Size(width, height),

                ForeColor = Text,

                Font = new Font(
                    "Segoe UI",
                    fontSize,
                    bold
                        ? FontStyle.Bold
                        : FontStyle.Regular)
            };
        }

        // ==========================================
        // PRIMARY BUTTON
        // ==========================================

        public static Button Button(
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            Button button = new Button
            {
                Text = text,

                Location = new Point(x, y),

                Size = new Size(width, height),

                BackColor = Red,

                ForeColor = White,

                FlatStyle = FlatStyle.Flat,

                Cursor = Cursors.Hand,

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),

                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                DarkRed;

            button.FlatAppearance.MouseDownBackColor =
                DarkRed;

            return button;
        }

        // ==========================================
        // SECONDARY BUTTON
        // ==========================================

        public static Button SecondaryButton(
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            Button button = Button(
                text, x, y, width, height);

            button.BackColor = White;

            button.ForeColor = Red;

            button.FlatAppearance.BorderSize = 1;

            button.FlatAppearance.BorderColor = Red;

            button.FlatAppearance.MouseOverBackColor =
                SoftRed;

            button.FlatAppearance.MouseDownBackColor =
                SoftRed;

            return button;
        }

        // ==========================================
        // TEXTBOX DESIGN
        // ==========================================

        public static TextBox TextBox(
            int x,
            int y,
            int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),

                Width = width,

                Font = new Font("Segoe UI", 12),

                ForeColor = Text,

                BackColor = White,

                BorderStyle = BorderStyle.FixedSingle
            };
        }

        // ==========================================
        // COMBOBOX DESIGN
        // ==========================================

        public static ComboBox ComboBox(
            int x,
            int y,
            int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),

                Width = width,

                Font = new Font("Segoe UI", 11),

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                FlatStyle = FlatStyle.Flat
            };
        }

        // ==========================================
        // DATAGRIDVIEW DESIGN
        // ==========================================

        public static DataGridView Grid(
            int x,
            int y,
            int width,
            int height)
        {
            DataGridView grid =
                new DataGridView
                {
                    Location = new Point(x, y),

                    Size = new Size(width, height),

                    BackgroundColor = White,

                    BorderStyle = BorderStyle.None,

                    ReadOnly = true,

                    AllowUserToAddRows = false,

                    AllowUserToDeleteRows = false,

                    AllowUserToResizeRows = false,

                    MultiSelect = false,

                    RowHeadersVisible = false,

                    SelectionMode =
                        DataGridViewSelectionMode
                        .FullRowSelect,

                    AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode
                        .Fill,

                    EnableHeadersVisualStyles = false,

                    GridColor =
                        Color.FromArgb(230, 230, 230),

                    CellBorderStyle =
                        DataGridViewCellBorderStyle
                        .SingleHorizontal
                };

            grid.ColumnHeadersDefaultCellStyle
                .BackColor = Red;

            grid.ColumnHeadersDefaultCellStyle
                .ForeColor = White;

            grid.ColumnHeadersDefaultCellStyle
                .SelectionBackColor = Red;

            grid.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            grid.ColumnHeadersHeight = 42;

            grid.RowTemplate.Height = 38;

            grid.DefaultCellStyle.BackColor = White;

            grid.DefaultCellStyle.ForeColor = Text;

            grid.DefaultCellStyle.SelectionBackColor =
                SoftRed;

            grid.DefaultCellStyle.SelectionForeColor =
                Text;

            grid.AlternatingRowsDefaultCellStyle
                .BackColor = Background;

            return grid;
        }

        // ==========================================
        // ERROR HANDLING
        // ==========================================

        public static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Solemate System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SUCCESS MESSAGE
        // ==========================================

        public static void Success(string message)
        {
            MessageBox.Show(
                message,
                "Solemate System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ==========================================
        // CONFIRMATION MESSAGE
        // ==========================================

        public static bool Confirm(string message)
        {
            return MessageBox.Show(
                message,
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.Yes;
        }

        // ==========================================
        // GET SELECTED RECORD ID
        // ==========================================

        public static int SelectedId(
            DataGridView grid)
        {
            if (grid.CurrentRow == null ||
                !grid.Columns.Contains("ID"))
            {
                throw new Exception(
                    "Please select a record first.");
            }

            return Convert.ToInt32(
                grid.CurrentRow.Cells["ID"].Value);
        }
    }
}