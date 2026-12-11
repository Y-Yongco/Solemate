using System;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        // ==========================================
        // LOGIN AUTHENTICATION
        // ==========================================

        private void btnLogin_Click(
            object sender, EventArgs e)
        {
            try
            {
                string username =
                    txtUsername.Text.Trim();

                string password =
                    txtPassword.Text;

                // Validate required fields.

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show(
                        "Please enter your username " +
                        "and password.",
                        "Login Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Authenticate through LINQ to SQL.

                SessionUser user =
                    Database.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();

                    return;
                }

                // ==================================
                // ADMIN LOGIN
                // ==================================

                if (user.Role == "Admin")
                {
                    using (FrmAdminDashboard dashboard =
                        new FrmAdminDashboard(user))
                    {
                        OpenDashboard(dashboard);
                    }
                }

                // ==================================
                // STAFF LOGIN
                // ==================================

                else if (user.Role == "Staff")
                {
                    using (FrmStaffDashboard dashboard =
                        new FrmStaffDashboard(user))
                    {
                        OpenDashboard(dashboard);
                    }
                }

                // ==================================
                // UNAUTHORIZED ROLE
                // ==================================

                else
                {
                    MessageBox.Show(
                        "Access denied.",
                        "Unauthorized Access",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Solemate System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // OPEN AUTHORIZED DASHBOARD
        // ==========================================

        private void OpenDashboard(Form dashboard)
        {
            txtPassword.Clear();

            Hide();

            try
            {
                dashboard.ShowDialog();
            }
            finally
            {
                ResetLogin();

                Show();

                Activate();

                txtUsername.Focus();
            }
        }

        // ==========================================
        // RESET LOGIN FIELDS
        // ==========================================

        private void ResetLogin()
        {
            txtUsername.Clear();

            txtPassword.Clear();

            chkShowPassword.Checked = false;

            txtPassword.UseSystemPasswordChar =
                true;
        }

        // ==========================================
        // SHOW PASSWORD
        // ==========================================

        private void chkShowPassword_CheckedChanged(
            object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // ==========================================
        // EXIT APPLICATION
        // ==========================================

        private void btnExit_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
