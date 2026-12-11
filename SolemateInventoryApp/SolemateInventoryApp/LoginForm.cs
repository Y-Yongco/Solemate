using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.ConfigureInventoryWindow(this, 720, 480, 500, 380);
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var employees = db.Employees
                        .Where(e => e.IsActive)
                        .OrderBy(e => e.RoleName)
                        .ThenBy(e => e.FullName)
                        .Select(e => new
                        {
                            e.EmployeeId,
                            DisplayText = e.FullName + " (" + e.RoleName + ")"
                        })
                        .ToList();

                    cboEmployee.DataSource = employees;
                    cboEmployee.DisplayMember = "DisplayText";
                    cboEmployee.ValueMember = "EmployeeId";
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Login Load Error");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cboEmployee.SelectedValue == null)
            {
                MessageBox.Show("Please select an active employee.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int empId = Convert.ToInt32(cboEmployee.SelectedValue);
                using (var db = DbHelper.CreateContext())
                {
                    var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == empId && x.IsActive);
                    if (emp == null)
                    {
                        MessageBox.Show("Employee account not found or inactive.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SessionContext.SignIn(emp.EmployeeId, emp.FullName, emp.RoleName);
                }

                Hide();
                using (var dashboard = new MainDashboardForm())
                {
                    dashboard.ShowDialog();
                }

                SessionContext.SignOut();
                LoadEmployees();
                Show();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Login Error");
            }
        }
    }
}