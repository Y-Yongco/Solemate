using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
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
                        .OrderBy(e => e.EmployeeId)
                        .Select(e => new
                        {
                            e.EmployeeId,
                            Display = e.FullName + " (" + e.RoleName + ")"
                        })
                        .ToList();

                    cboEmployee.DataSource = employees;
                    cboEmployee.DisplayMember = "Display";
                    cboEmployee.ValueMember = "EmployeeId";

                    if (employees.Count > 0)
                    {
                        cboEmployee.SelectedIndex = 0;
                        UpdateSelectedRolePreview();
                    }
                    else
                    {
                        lblRolePreview.Text = "Role: None (No active employees found)";
                        btnLogin.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Employees Error");
                btnLogin.Enabled = false;
            }
        }

        private void UpdateSelectedRolePreview()
        {
            if (cboEmployee.SelectedValue == null || !int.TryParse(cboEmployee.SelectedValue.ToString(), out int empId))
            {
                lblRolePreview.Text = "Role: Unknown";
                return;
            }

            using (var db = DbHelper.CreateContext())
            {
                var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == empId && e.IsActive);
                if (emp != null)
                {
                    lblRolePreview.Text = string.Format("Selected Role: {0}", emp.RoleName);
                }
            }
        }

        private void cboEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSelectedRolePreview();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cboEmployee.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select an active employee account.",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int empId = Convert.ToInt32(cboEmployee.SelectedValue);

            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == empId && x.IsActive);
                    if (emp == null)
                    {
                        MessageBox.Show(
                            "Selected employee is inactive or no longer exists.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        LoadEmployees();
                        return;
                    }

                    SessionContext.SetUser(emp.EmployeeId, emp.FullName, emp.RoleName);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Login Error");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}