using System.Linq;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    internal static class Ui
    {
        internal static readonly Color Red = Color.FromArgb(204, 12, 49);
        internal static void Safe(Action a) { try { a(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Solemate", MessageBoxButtons.OK, MessageBoxIcon.Warning); } }
        internal static DataRow Selected(DataGridView grid) { var row = grid.CurrentRow; var item = row == null ? null : row.DataBoundItem as DataRowView; if (item == null) throw new InvalidOperationException("Select a record first."); return item.Row; }
        internal static int Id(DataGridView grid, string column) { return Convert.ToInt32(Selected(grid)[column]); }
        internal static void Bind(DataGridView grid, DataTable t) { grid.DataSource = t; foreach (DataGridViewColumn c in grid.Columns) { if (c.Name.EndsWith("Id", StringComparison.Ordinal)) c.Visible = false; if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N2"; } }
        internal static void Combo(ComboBox box, DataTable t, string display, string value) { box.DataSource = t; box.DisplayMember = display; box.ValueMember = value; }
        internal static void LoadLogo(PictureBox logo) { var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Solemate.png"); if (System.IO.File.Exists(path)) { using (var src = Image.FromFile(path)) logo.Image = new Bitmap(src); logo.Disposed += delegate { if (logo.Image != null) logo.Image.Dispose(); }; } }
        internal static void Open(Form owner, Form child) { using (child) child.ShowDialog(owner); }
    }
}
