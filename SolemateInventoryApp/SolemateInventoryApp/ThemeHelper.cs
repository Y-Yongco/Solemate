using System;
using System.ComponentModel;
using System.Data;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    internal sealed class StockChoice
    {
        public int ItemId { get; set; }
        public int CurrentStockQty { get; set; }
        public int RestockThreshold { get; set; }
        public string Display { get; set; }
    }

    public static class ThemeHelper
    {
        public static readonly Color PrimaryRed = Color.FromArgb(185, 28, 28);
        public static readonly Color DarkRed = Color.FromArgb(135, 18, 18);
        public static readonly Color SoftRedBg = Color.FromArgb(254, 242, 242);
        public static readonly Color PageBg = Color.FromArgb(248, 249, 250);
        public static readonly Color WhiteBg = Color.White;
        public static readonly Color BorderGray = Color.FromArgb(220, 220, 220);
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);

        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = PageBg;
            form.ForeColor = TextDark;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            StyleControls(form.Controls);
        }

        // Normal, resizable windows. Fit the initial client size to the current monitor.
        internal static void ConfigureInventoryWindow(Form form, int width, int height, int minWidth, int minHeight)
        {
            var area = Screen.FromControl(form).WorkingArea;
            int frameWidth = form.Width - form.ClientSize.Width;
            int frameHeight = form.Height - form.ClientSize.Height;
            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimumSize = new Size(Math.Min(minWidth + frameWidth, area.Width), Math.Min(minHeight + frameHeight, area.Height));
            form.ClientSize = new Size(Math.Min(width, Math.Max(1, area.Width - frameWidth - 32)),
                Math.Min(height, Math.Max(1, area.Height - frameHeight - 32)));
        }

        internal static void CenterCard(Panel host, Panel card)
        {
            Action arrange = delegate
            {
                host.AutoScrollPosition = Point.Empty;
                card.Location = new Point(Math.Max(12, (host.ClientSize.Width - card.Width) / 2),
                    Math.Max(12, (host.ClientSize.Height - card.Height) / 2));
                host.AutoScrollMinSize = new Size(card.Width + 24, card.Height + 24);
            };
            host.Resize += delegate { arrange(); };
            arrange();
        }

        // DataView supplies native header sorting for LINQ results without changing their data model.
        internal static void BindRows<T>(DataGridView grid, IEnumerable<T> rows, string key, string defaultSort)
        {
            var old = grid.DataSource as DataView;
            string sort = old == null || string.IsNullOrEmpty(old.Sort) ? defaultSort : old.Sort;
            object selected = grid.CurrentRow != null && grid.Columns.Contains(key) ? grid.CurrentRow.Cells[key].Value : null;
            var table = new DataTable();
            var properties = TypeDescriptor.GetProperties(typeof(T));
            foreach (PropertyDescriptor p in properties)
                table.Columns.Add(p.Name, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
            foreach (T item in rows)
            {
                var row = table.NewRow();
                foreach (PropertyDescriptor p in properties) row[p.Name] = p.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            var view = table.DefaultView;
            view.Sort = sort;
            grid.DataSource = view;
            foreach (DataGridViewColumn col in grid.Columns) col.SortMode = DataGridViewColumnSortMode.Automatic;
            if (selected != null)
            {
                grid.ClearSelection();
                grid.CurrentCell = null;
                foreach (DataGridViewRow row in grid.Rows)
                    if (object.Equals(row.Cells[key].Value, selected))
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                            if (cell.Visible && cell.OwningColumn.Name != key) { grid.CurrentCell = cell; break; }
                        row.Selected = true;
                        break;
                    }
            }
        }

        internal static void Column(DataGridView grid, string name, string heading, float weight, string format = null, bool numeric = false)
        {
            if (!grid.Columns.Contains(name)) return;
            var column = grid.Columns[name];
            column.HeaderText = heading;
            column.FillWeight = weight;
            column.MinimumWidth = 65;
            if (format != null) column.DefaultCellStyle.Format = format;
            if (numeric) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        internal static void HideColumn(DataGridView grid, string name)
        {
            if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false;
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Panel pnl)
                {
                    string tag = pnl.Tag != null ? pnl.Tag.ToString() : string.Empty;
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
                    bool isPrimary = btn.Tag != null && btn.Tag.ToString() == "Primary";
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = isPrimary ? PrimaryRed : BorderGray;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.BackColor = isPrimary ? PrimaryRed : WhiteBg;
                    btn.ForeColor = isPrimary ? WhiteBg : PrimaryRed;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.DefaultCellStyle.BackColor = WhiteBg;
                    dgv.DefaultCellStyle.ForeColor = TextDark;
                    dgv.DefaultCellStyle.SelectionBackColor = SoftRedBg;
                    dgv.DefaultCellStyle.SelectionForeColor = TextDark;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
                    dgv.RowHeadersVisible = false;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.ReadOnly = true;
                    dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
                    dgv.MultiSelect = false;
                    dgv.AllowUserToAddRows = false;
                    dgv.AllowUserToDeleteRows = false;
                    dgv.AllowUserToResizeRows = false;
                    dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                    dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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