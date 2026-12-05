using System;
using System.Data;
using System.Windows.Forms;

namespace SolemateSystem
{
    public partial class FrmUserManagement : Form
    {
        private readonly SessionUser currentUser;

        private DataTable userRecords;

        private int selectedEmployeeId = 0;

        private bool selectedAccountActive;

        private bool loadingUsers;

        // ==========================================
        // CONSTRUCTORS
        // ==========================================

        public FrmUserManagement()
        {
            InitializeComponent();
        }

        public FrmUserManagement(SessionUser user)
            : this()
        {
            if (user == null || user.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }

            currentUser = user;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void FrmUserManagement_Load(
            object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (currentUser == null)
            {
                Close();
                return;
            }

            lblCurrentAdmin.Text =
                "Administrator: " +
                currentUser.FullName;

            cmbRole.SelectedIndex = 1;

            Execute(() => LoadUsers());
        }

        // ==========================================
        // ERROR HANDLING
        // ==========================================

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "User Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(
                message,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(
                message,
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.Yes;
        }

        // ==========================================
        // LOAD REGISTERED USERS
        // ==========================================

        private void LoadUsers()
        {
            loadingUsers = true;

            try
            {
                DataTable records =
                    Database.GetUsers(currentUser);

                userRecords = records.Clone();

                foreach (DataRow row in records.Rows)
                {
                    string role =
                        Convert.ToString(row["Role"]);

                    if (role == "Admin" ||
                        role == "Staff")
                    {
                        userRecords.ImportRow(row);
                    }
                }

                ApplySearch();
            }
            finally
            {
                loadingUsers = false;
            }

            ClearFields();
        }

        // ==========================================
        // SEARCH USERS
        // ==========================================

        private void ApplySearch()
        {
            if (userRecords == null)
                return;

            bool previousLoading = loadingUsers;

            loadingUsers = true;

            try
            {
                string search =
                    txtSearch.Text.Trim();

                DataTable filtered =
                    userRecords.Clone();

                foreach (DataRow row in userRecords.Rows)
                {
                    string name =
                        Convert.ToString(row["Name"]);

                    string username =
                        Convert.ToString(row["Username"]);

                    string role =
                        Convert.ToString(row["Role"]);

                    string status =
                        Convert.ToBoolean(row["Active"])
                        ? "Active"
                        : "Inactive";

                    bool matches =
                        name.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                            >= 0 ||

                        username.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                            >= 0 ||

                        role.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                            >= 0 ||

                        status.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                            >= 0;

                    if (matches)
                    {
                        filtered.ImportRow(row);
                    }
                }

                dgvUsers.DataSource = filtered;

                if (dgvUsers.Columns.Contains("Name"))
                {
                    dgvUsers.Columns["Name"].HeaderText =
                        "Full Name";
                }

                if (dgvUsers.Columns.Contains("ID"))
                {
                    dgvUsers.Columns["ID"].FillWeight = 40;
                }

                if (dgvUsers.Columns.Contains("Active"))
                {
                    dgvUsers.Columns["Active"].FillWeight = 50;
                }

                lblRecordCount.Text =
                    filtered.Rows.Count +
                    " registered account(s)";

                dgvUsers.ClearSelection();
                dgvUsers.CurrentCell = null;
            }
            finally
            {
                loadingUsers = previousLoading;
            }

            ClearFields();
        }

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            Execute(() => ApplySearch());
        }

        // ==========================================
        // SELECT USER FROM TABLE
        // ==========================================

        private void dgvUsers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (loadingUsers || e.RowIndex < 0)
                return;

            Execute(() =>
            {
                DataGridViewRow row =
                    dgvUsers.Rows[e.RowIndex];

                DataRowView record =
                    row.DataBoundItem as DataRowView;

                if (record == null)
                    return;

                selectedEmployeeId =
                    Convert.ToInt32(record["ID"]);

                selectedAccountActive =
                    Convert.ToBoolean(record["Active"]);

                txtFullName.Text =
                    Convert.ToString(record["Name"]);

                txtUsername.Text =
                    Convert.ToString(record["Username"]);

                cmbRole.SelectedItem =
                    Convert.ToString(record["Role"]);

                txtPassword.Clear();

                txtConfirmPassword.Clear();

                lblSelectedUser.Text =
                    "Selected User ID: " +
                    selectedEmployeeId;

                lblAccountStatus.Text =
                    selectedAccountActive
                    ? "Status: Active"
                    : "Status: Inactive";

                lblAccountStatus.ForeColor =
                    selectedAccountActive
                    ? System.Drawing.Color.DarkGreen
                    : Theme.Red;

                UpdateActionButtons();
            });
        }

        // ==========================================
        // VALIDATE ACCOUNT FIELDS
        // ==========================================

        private void ValidateFields(
            bool requirePassword)
        {
            if (string.IsNullOrWhiteSpace(
                txtFullName.Text))
            {
                throw new Exception(
                    "Please enter the full name.");
            }

            if (string.IsNullOrWhiteSpace(
                txtUsername.Text))
            {
                throw new Exception(
                    "Please enter the username.");
            }

            if (cmbRole.SelectedItem == null)
            {
                throw new Exception(
                    "Please select a role.");
            }

            if (requirePassword)
            {
                ValidatePasswords();
            }
        }

        private void ValidatePasswords()
        {
            if (string.IsNullOrWhiteSpace(
                txtPassword.Text) ||
                txtPassword.Text.Length < 8)
            {
                throw new Exception(
                    "Password must contain at least " +
                    "8 characters.");
            }

            if (txtPassword.Text !=
                txtConfirmPassword.Text)
            {
                throw new Exception(
                    "Passwords do not match.");
            }
        }

        private void RequireSelectedUser()
        {
            if (selectedEmployeeId <= 0)
            {
                throw new Exception(
                    "Please select a user from the table.");
            }
        }

        // ==========================================
        // ADD NEW USER
        // ==========================================

        private void btnAdd_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                ValidateFields(true);

                if (!Confirm(
                    "Create this new user account?"))
                {
                    return;
                }

                Database.CreateAccount(
                    currentUser,
                    txtFullName.Text.Trim(),
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    cmbRole.SelectedItem.ToString());

                LoadUsers();

                ShowSuccess(
                    "User account created successfully.");
            });
        }

        // ==========================================
        // UPDATE EXISTING USER
        // ==========================================

        private void btnUpdate_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                RequireSelectedUser();

                ValidateFields(false);

                if (txtPassword.Text.Length > 0 ||
                    txtConfirmPassword.Text.Length > 0)
                {
                    throw new Exception(
                        "Use Reset Password to change " +
                        "the selected user's password.");
                }

                if (!Confirm(
                    "Update the selected user account?"))
                {
                    return;
                }

                Database.UpdateAccount(
                    currentUser,
                    selectedEmployeeId,
                    txtFullName.Text.Trim(),
                    txtUsername.Text.Trim(),
                    cmbRole.SelectedItem.ToString());

                LoadUsers();

                ShowSuccess(
                    "User account updated successfully.");
            });
        }

        // ==========================================
        // DELETE USER
        // ==========================================

        private void btnDelete_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                RequireSelectedUser();

                if (!Confirm(
                    "Delete the selected account?\n\n" +
                    "The account will be deactivated. " +
                    "Historical records will be preserved."))
                {
                    return;
                }

                Database.DeleteAccount(
                    currentUser,
                    selectedEmployeeId);

                LoadUsers();

                ShowSuccess(
                    "Account deleted and deactivated.");
            });
        }

        // ==========================================
        // ACTIVATE / DEACTIVATE
        // ==========================================

        private void btnStatus_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                RequireSelectedUser();

                bool newStatus =
                    !selectedAccountActive;

                string action =
                    newStatus
                    ? "activate"
                    : "deactivate";

                if (!Confirm(
                    "Are you sure you want to " +
                    action + " this account?"))
                {
                    return;
                }

                Database.SetAccountStatus(
                    currentUser,
                    selectedEmployeeId,
                    newStatus);

                LoadUsers();

                ShowSuccess(
                    "Account status updated successfully.");
            });
        }

        // ==========================================
        // RESET PASSWORD
        // ==========================================

        private void btnResetPassword_Click(
            object sender, EventArgs e)
        {
            Execute(() =>
            {
                RequireSelectedUser();

                ValidatePasswords();

                if (!Confirm(
                    "Reset the password of the " +
                    "selected account?"))
                {
                    return;
                }

                Database.ResetAccountPassword(
                    currentUser,
                    selectedEmployeeId,
                    txtPassword.Text);

                LoadUsers();

                ShowSuccess(
                    "Password reset successfully.");
            });
        }

        // ==========================================
        // ENABLE / DISABLE ACTION BUTTONS
        // ==========================================

        private void UpdateActionButtons()
        {
            bool hasSelection =
                selectedEmployeeId > 0;

            bool isOwnAccount =
                currentUser != null &&
                selectedEmployeeId ==
                currentUser.EmployeeId;

            btnAdd.Enabled = !hasSelection;

            btnUpdate.Enabled = hasSelection;

            btnDelete.Enabled =
                hasSelection &&
                !isOwnAccount &&
                selectedAccountActive;

            btnStatus.Enabled =
                hasSelection &&
                !isOwnAccount;

            btnResetPassword.Enabled =
                hasSelection;

            btnStatus.Text =
                hasSelection
                ? (selectedAccountActive
                    ? "Deactivate"
                    : "Activate")
                : "Activate / Deactivate";
        }

        // ==========================================
        // CLEAR INPUT FIELDS
        // ==========================================

        private void ClearFields()
        {
            selectedEmployeeId = 0;

            selectedAccountActive = false;

            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            cmbRole.SelectedIndex = 1;

            chkShowPassword.Checked = false;

            lblSelectedUser.Text =
                "No user selected";

            lblAccountStatus.Text =
                "Status: New Account";

            lblAccountStatus.ForeColor =
                System.Drawing.Color.Gray;

            dgvUsers.ClearSelection();

            dgvUsers.CurrentCell = null;

            UpdateActionButtons();
        }

        private void btnClear_Click(
            object sender, EventArgs e)
        {
            ClearFields();

            txtFullName.Focus();
        }

        // ==========================================
        // REFRESH USER RECORDS
        // ==========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            Execute(() => LoadUsers());
        }

        // ==========================================
        // SHOW / HIDE PASSWORD
        // ==========================================

        private void chkShowPassword_CheckedChanged(
            object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;

            txtConfirmPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // ==========================================
        // BACK TO ADMIN DASHBOARD
        // ==========================================

        private void btnBack_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}
