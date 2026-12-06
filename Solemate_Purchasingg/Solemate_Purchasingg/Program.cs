using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using SolematePurchasing.Data;
using SolematePurchasing.Forms;

namespace Solemate_Purchasingg
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#if DEBUG
            try
            {
                int employeeId;
                using (var db = new SolemateDataContext())
                using (var selector = new Form())
                {
                    var employees = db.Employees
                        .Where(e => e.IsActive && (e.RoleName == "Admin" || e.RoleName == "Staff"))
                        .OrderBy(e => e.EmployeeId)
                        .Select(e => new { e.EmployeeId, DisplayName = e.FullName + " (" + e.RoleName + ")" }).ToList();
                    if (employees.Count == 0) throw new InvalidOperationException("No active employees found.");
                    selector.Text = "Solemate - Development testing only";
                    selector.StartPosition = FormStartPosition.CenterScreen;
                    selector.ClientSize = new Size(440, 165);
                    selector.FormBorderStyle = FormBorderStyle.FixedDialog;
                    selector.MaximizeBox = false;
                    selector.BackColor = Color.White;
                    var label = new Label { Text = "Select a test employee (not an authenticated login)", AutoSize = true, Location = new Point(20, 15) };
                    var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(20, 45), Width = 400, DisplayMember = "DisplayName", ValueMember = "EmployeeId", DataSource = employees };
                    var button = new Button { Text = "OPEN PURCHASING", Location = new Point(20, 90), Size = new Size(400, 42), BackColor = Color.FromArgb(204, 12, 49), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK, UseVisualStyleBackColor = false };
                    selector.Controls.Add(label);
                    selector.Controls.Add(combo);
                    selector.Controls.Add(button);
                    selector.AcceptButton = button;
                    if (selector.ShowDialog() != DialogResult.OK) return;
                    employeeId = Convert.ToInt32(combo.SelectedValue);
                }
                Application.Run(new PurchasingForm(new EmployeeSession(employeeId)));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Solemate startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
#else
            MessageBox.Show("Connect the purchasing module to your authenticated login before release.");
#endif
        }
    }
}
