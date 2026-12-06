using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public static class ThemeHelper
    {
        public static readonly Color PrimaryRed = Color.FromArgb(185, 28, 28);
        public static readonly Color DarkRed = Color.FromArgb(135, 18, 18);
        public static readonly Color SoftRedBg = Color.FromArgb(254, 242, 242);
        public static readonly Color PageBg = Color.FromArgb(248, 249, 250);
        public static readonly Color WhiteBg = Color.White;
        public static readonly Color BorderGray = Color.FromArgb(220, 220, 220);
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);
        public static readonly Color AlternatingRowBg = Color.FromArgb(250, 250, 250);

        public static readonly Font RegularFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);

        public static void ApplyFormTheme(Form form)
        {
            if (form == null) return;

            form.BackColor = PageBg;
            form.ForeColor = TextDark;
            form.Font = RegularFont;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                form.WindowState = FormWindowState.Maximized;
            }

            StyleControls(form.Controls);
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                string tag = c.Tag?.ToString() ?? string.Empty;

                if (c is Panel pnl)
                {
                    if (tag == "HeaderBar")
                    {
                        pnl.BackColor = PrimaryRed;
                        pnl.ForeColor = WhiteBg;
                    }
                    else if (tag == "Card")
                    {
                        pnl.BackColor = WhiteBg;
                        pnl.BorderStyle = BorderStyle.FixedSingle;
                    }
                }
                else if (c is Button btn)
                {
                    bool isPrimary = tag == "Primary";
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = isPrimary ? PrimaryRed : BorderGray;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.BackColor = isPrimary ? PrimaryRed : WhiteBg;
                    btn.ForeColor = isPrimary ? WhiteBg : PrimaryRed;
                    btn.Font = BoldFont;
                    btn.Cursor = Cursors.Hand;
                }
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = WhiteBg;
                    dgv.BorderStyle = BorderStyle.FixedSingle;
                    dgv.GridColor = BorderGray;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersHeight = 36;
                    dgv.RowTemplate.Height = 30;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryRed;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = WhiteBg;
                    dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
                    dgv.DefaultCellStyle.BackColor = WhiteBg;
                    dgv.DefaultCellStyle.ForeColor = TextDark;
                    dgv.DefaultCellStyle.SelectionBackColor = SoftRedBg;
                    dgv.DefaultCellStyle.SelectionForeColor = TextDark;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = AlternatingRowBg;
                    dgv.RowHeadersVisible = false;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.ReadOnly = true;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                if (c.HasChildren)
                {
                    StyleControls(c.Controls);
                }
            }
        }
    }
}