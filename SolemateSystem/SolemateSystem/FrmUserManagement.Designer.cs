using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmUserManagement
    {
        private System.ComponentModel.IContainer
            components = null;

        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlUsers;
        private Panel pnlAccount;
        private Panel pnlFooter;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCurrentAdmin;

        private Label lblSearch;
        private Label lblRecordCount;

        private Label lblAccountTitle;
        private Label lblSelectedUser;
        private Label lblAccountStatus;

        private Label lblFullName;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label lblRole;

        private TextBox txtSearch;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        private ComboBox cmbRole;

        private CheckBox chkShowPassword;

        private DataGridView dgvUsers;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnStatus;
        private Button btnResetPassword;
        private Button btnClear;
        private Button btnRefresh;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlBody = new Panel();
            this.pnlUsers = new Panel();
            this.pnlAccount = new Panel();
            this.pnlFooter = new Panel();

            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblCurrentAdmin = new Label();

            this.lblSearch = new Label();
            this.lblRecordCount = new Label();

            this.lblAccountTitle = new Label();
            this.lblSelectedUser = new Label();
            this.lblAccountStatus = new Label();

            this.lblFullName = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblConfirmPassword = new Label();
            this.lblRole = new Label();

            this.txtSearch = new TextBox();
            this.txtFullName = new TextBox();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtConfirmPassword = new TextBox();

            this.cmbRole = new ComboBox();

            this.chkShowPassword = new CheckBox();

            this.dgvUsers = new DataGridView();

            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnStatus = new Button();
            this.btnResetPassword = new Button();
            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.btnBack = new Button();

            this.SuspendLayout();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlUsers.SuspendLayout();
            this.pnlAccount.SuspendLayout();
            this.pnlFooter.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                this.dgvUsers).BeginInit();

            // ==========================================
            // HEADER
            // ==========================================

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Dock = DockStyle.Top;

            this.pnlHeader.Height = 95;

            this.pnlHeader.BackColor =
                Color.FromArgb(200, 16, 46);

            ConfigureLabel(
                this.lblTitle,
                "lblTitle",
                "User Management",
                20, 10, 500, 40,
                24, true);

            this.lblTitle.ForeColor = Color.White;

            ConfigureLabel(
                this.lblSubtitle,
                "lblSubtitle",
                "Manage authorized Solemate accounts.",
                23, 53, 500, 25,
                10, false);

            this.lblSubtitle.ForeColor =
                Color.White;

            ConfigureLabel(
                this.lblCurrentAdmin,
                "lblCurrentAdmin",
                "Administrator",
                590, 25, 380, 40,
                11, true);

            this.lblCurrentAdmin.ForeColor =
                Color.White;

            this.lblCurrentAdmin.TextAlign =
                ContentAlignment.MiddleRight;

            this.lblCurrentAdmin.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            this.pnlHeader.Controls.AddRange(
                new Control[]
                {
                    this.lblTitle,
                    this.lblSubtitle,
                    this.lblCurrentAdmin
                });

            // ==========================================
            // MAIN SCROLLABLE BODY
            // ==========================================

            this.pnlBody.Name = "pnlBody";

            this.pnlBody.Dock = DockStyle.Fill;

            this.pnlBody.BackColor =
                Color.FromArgb(245, 245, 245);

            this.pnlBody.AutoScroll = true;

            this.pnlBody.AutoScrollMinSize =
                new Size(980, 480);

            // ==========================================
            // USER RECORDS PANEL
            // ==========================================

            this.pnlUsers.Name = "pnlUsers";

            this.pnlUsers.Location =
                new Point(15, 15);

            this.pnlUsers.Size =
                new Size(550, 450);

            this.pnlUsers.BackColor = Color.White;

            this.pnlUsers.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblSearch,
                "lblSearch",
                "Search Users",
                15, 12, 300, 25,
                11, true);

            ConfigureTextBox(
                this.txtSearch,
                "txtSearch",
                15, 42, 390,
                120);

            this.txtSearch.TextChanged +=
                this.txtSearch_TextChanged;

            ConfigureButton(
                this.btnRefresh,
                "btnRefresh",
                "Refresh",
                415, 40, 115, 32);

            this.btnRefresh.Click +=
                this.btnRefresh_Click;

            // ==========================================
            // USERS DATAGRIDVIEW
            // ==========================================

            this.dgvUsers.Name = "dgvUsers";

            this.dgvUsers.Location =
                new Point(15, 90);

            this.dgvUsers.Size =
                new Size(515, 310);

            this.dgvUsers.BackgroundColor =
                Color.White;

            this.dgvUsers.BorderStyle =
                BorderStyle.None;

            this.dgvUsers.ReadOnly = true;

            this.dgvUsers.AllowUserToAddRows = false;

            this.dgvUsers.AllowUserToDeleteRows = false;

            this.dgvUsers.AllowUserToResizeRows = false;

            this.dgvUsers.MultiSelect = false;

            this.dgvUsers.RowHeadersVisible = false;

            this.dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvUsers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvUsers.EnableHeadersVisualStyles =
                false;

            this.dgvUsers.ColumnHeadersHeight = 40;

            this.dgvUsers.RowTemplate.Height = 35;

            this.dgvUsers.GridColor =
                Color.FromArgb(230, 230, 230);

            this.dgvUsers.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;

            this.dgvUsers.ColumnHeadersDefaultCellStyle
                .BackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvUsers.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            this.dgvUsers.ColumnHeadersDefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(200, 16, 46);

            this.dgvUsers.ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            this.dgvUsers.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            this.dgvUsers.DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(255, 240, 242);

            this.dgvUsers.DefaultCellStyle
                .SelectionForeColor =
                Color.FromArgb(37, 37, 37);

            this.dgvUsers.AlternatingRowsDefaultCellStyle
                .BackColor =
                Color.FromArgb(248, 248, 248);

            this.dgvUsers.CellClick +=
                this.dgvUsers_CellClick;

            ConfigureLabel(
                this.lblRecordCount,
                "lblRecordCount",
                "0 registered account(s)",
                15, 410, 500, 25,
                10, false);

            this.lblRecordCount.ForeColor =
                Color.Gray;

            this.pnlUsers.Controls.AddRange(
                new Control[]
                {
                    this.lblSearch,
                    this.txtSearch,
                    this.btnRefresh,
                    this.dgvUsers,
                    this.lblRecordCount
                });

            // ==========================================
            // ACCOUNT INFORMATION PANEL
            // ==========================================

            this.pnlAccount.Name = "pnlAccount";

            this.pnlAccount.Location =
                new Point(580, 15);

            this.pnlAccount.Size =
                new Size(385, 450);

            this.pnlAccount.BackColor =
                Color.White;

            this.pnlAccount.BorderStyle =
                BorderStyle.FixedSingle;

            ConfigureLabel(
                this.lblAccountTitle,
                "lblAccountTitle",
                "Account Information",
                15, 10, 350, 30,
                15, true);

            ConfigureLabel(
                this.lblSelectedUser,
                "lblSelectedUser",
                "No user selected",
                15, 42, 350, 20,
                9, false);

            this.lblSelectedUser.ForeColor =
                Color.Gray;

            ConfigureLabel(
                this.lblAccountStatus,
                "lblAccountStatus",
                "Status: New Account",
                15, 62, 350, 20,
                9, true);

            this.lblAccountStatus.ForeColor =
                Color.Gray;

            // ==========================================
            // FULL NAME
            // ==========================================

            ConfigureLabel(
                this.lblFullName,
                "lblFullName",
                "Full Name",
                15, 90, 350, 22,
                10, true);

            ConfigureTextBox(
                this.txtFullName,
                "txtFullName",
                15, 115, 350,
                120);

            // ==========================================
            // USERNAME
            // ==========================================

            ConfigureLabel(
                this.lblUsername,
                "lblUsername",
                "Username",
                15, 150, 170, 22,
                10, true);

            ConfigureTextBox(
                this.txtUsername,
                "txtUsername",
                15, 175, 170,
                50);

            // ==========================================
            // ROLE
            // ==========================================

            ConfigureLabel(
                this.lblRole,
                "lblRole",
                "Role",
                195, 150, 170, 22,
                10, true);

            this.cmbRole.Name = "cmbRole";

            this.cmbRole.Location =
                new Point(195, 175);

            this.cmbRole.Size =
                new Size(170, 28);

            this.cmbRole.Font =
                new Font("Segoe UI", 11);

            this.cmbRole.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbRole.Items.AddRange(
                new object[]
                {
                    "Admin",
                    "Staff"
                });

            // ==========================================
            // PASSWORD
            // ==========================================

            ConfigureLabel(
                this.lblPassword,
                "lblPassword",
                "Password",
                15, 210, 170, 22,
                10, true);

            ConfigureTextBox(
                this.txtPassword,
                "txtPassword",
                15, 235, 170,
                128);

            this.txtPassword.UseSystemPasswordChar =
                true;

            // ==========================================
            // CONFIRM PASSWORD
            // ==========================================

            ConfigureLabel(
                this.lblConfirmPassword,
                "lblConfirmPassword",
                "Confirm Password",
                195, 210, 170, 22,
                10, true);

            ConfigureTextBox(
                this.txtConfirmPassword,
                "txtConfirmPassword",
                195, 235, 170,
                128);

            this.txtConfirmPassword
                .UseSystemPasswordChar = true;

            // ==========================================
            // SHOW PASSWORD
            // ==========================================

            this.chkShowPassword.Name =
                "chkShowPassword";

            this.chkShowPassword.Text =
                "Show password";

            this.chkShowPassword.Location =
                new Point(15, 270);

            this.chkShowPassword.AutoSize = true;

            this.chkShowPassword.CheckedChanged +=
                this.chkShowPassword_CheckedChanged;

            // ==========================================
            // ADD USER BUTTON
            // ==========================================

            ConfigureButton(
                this.btnAdd,
                "btnAdd",
                "Add User",
                15, 305, 170, 36);

            this.btnAdd.Click +=
                this.btnAdd_Click;

            // ==========================================
            // UPDATE USER BUTTON
            // ==========================================

            ConfigureButton(
                this.btnUpdate,
                "btnUpdate",
                "Update User",
                195, 305, 170, 36);

            this.btnUpdate.Enabled = false;

            this.btnUpdate.Click +=
                this.btnUpdate_Click;

            // ==========================================
            // DELETE USER BUTTON
            // ==========================================

            ConfigureButton(
                this.btnDelete,
                "btnDelete",
                "Delete User",
                15, 350, 170, 36);

            this.btnDelete.Enabled = false;

            this.btnDelete.Click +=
                this.btnDelete_Click;

            // ==========================================
            // ACCOUNT STATUS BUTTON
            // ==========================================

            ConfigureButton(
                this.btnStatus,
                "btnStatus",
                "Activate / Deactivate",
                195, 350, 170, 36);

            this.btnStatus.Enabled = false;

            this.btnStatus.Click +=
                this.btnStatus_Click;

            // ==========================================
            // RESET PASSWORD BUTTON
            // ==========================================

            ConfigureButton(
                this.btnResetPassword,
                "btnResetPassword",
                "Reset Password",
                15, 395, 170, 36);

            this.btnResetPassword.Enabled = false;

            this.btnResetPassword.Click +=
                this.btnResetPassword_Click;

            // ==========================================
            // CLEAR FIELDS BUTTON
            // ==========================================

            ConfigureButton(
                this.btnClear,
                "btnClear",
                "Clear Fields",
                195, 395, 170, 36);

            this.btnClear.BackColor = Color.White;

            this.btnClear.ForeColor =
                Color.FromArgb(200, 16, 46);

            this.btnClear.FlatAppearance.BorderSize =
                1;

            this.btnClear.FlatAppearance.BorderColor =
                Color.FromArgb(200, 16, 46);

            this.btnClear.FlatAppearance
                .MouseOverBackColor =
                Color.FromArgb(255, 240, 242);

            this.btnClear.Click +=
                this.btnClear_Click;

            // ==========================================
            // ADD ACCOUNT PANEL CONTROLS
            // ==========================================

            this.pnlAccount.Controls.AddRange(
                new Control[]
                {
                    this.lblAccountTitle,
                    this.lblSelectedUser,
                    this.lblAccountStatus,
                    this.lblFullName,
                    this.txtFullName,
                    this.lblUsername,
                    this.txtUsername,
                    this.lblRole,
                    this.cmbRole,
                    this.lblPassword,
                    this.txtPassword,
                    this.lblConfirmPassword,
                    this.txtConfirmPassword,
                    this.chkShowPassword,
                    this.btnAdd,
                    this.btnUpdate,
                    this.btnDelete,
                    this.btnStatus,
                    this.btnResetPassword,
                    this.btnClear
                });

            this.pnlBody.Controls.Add(
                this.pnlUsers);

            this.pnlBody.Controls.Add(
                this.pnlAccount);

            // ==========================================
            // FOOTER PANEL
            // ==========================================

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Dock = DockStyle.Bottom;

            this.pnlFooter.Height = 55;

            this.pnlFooter.BackColor = Color.White;

            ConfigureButton(
                this.btnBack,
                "btnBack",
                "Back to Dashboard",
                15, 8, 220, 38);

            this.btnBack.Click +=
                this.btnBack_Click;

            this.pnlFooter.Controls.Add(
                this.btnBack);

            // ==========================================
            // MAIN FORM SETTINGS
            // ==========================================

            this.AutoScaleDimensions =
                new SizeF(7F, 15F);

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.ClientSize =
                new Size(1000, 630);

            this.MinimumSize =
                new Size(800, 500);

            this.BackColor =
                Color.FromArgb(245, 245, 245);

            this.Font =
                new Font("Segoe UI", 9);

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.FormBorderStyle =
                FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            this.Name = "FrmUserManagement";

            this.Text =
                "Solemate Management System - " +
                "User Management";

            this.Controls.Add(this.pnlBody);

            this.Controls.Add(this.pnlFooter);

            this.Controls.Add(this.pnlHeader);

            this.Load +=
                this.FrmUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)
                this.dgvUsers).EndInit();

            this.pnlFooter.ResumeLayout(false);
            this.pnlAccount.ResumeLayout(false);
            this.pnlUsers.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        // ==========================================
        // LABEL DESIGN HELPER
        // ==========================================

        private void ConfigureLabel(
            Label label,
            string name,
            string text,
            int x,
            int y,
            int width,
            int height,
            int fontSize,
            bool bold)
        {
            label.Name = name;

            label.Text = text;

            label.Location =
                new Point(x, y);

            label.Size =
                new Size(width, height);

            label.Font =
                new Font(
                    "Segoe UI",
                    fontSize,
                    bold
                    ? FontStyle.Bold
                    : FontStyle.Regular);

            label.ForeColor =
                Color.FromArgb(37, 37, 37);
        }

        // ==========================================
        // TEXTBOX DESIGN HELPER
        // ==========================================

        private void ConfigureTextBox(
            TextBox textBox,
            string name,
            int x,
            int y,
            int width,
            int maxLength)
        {
            textBox.Name = name;

            textBox.Location =
                new Point(x, y);

            textBox.Size =
                new Size(width, 30);

            textBox.Font =
                new Font("Segoe UI", 11);

            textBox.BorderStyle =
                BorderStyle.FixedSingle;

            textBox.MaxLength = maxLength;
        }

        // ==========================================
        // BUTTON DESIGN HELPER
        // ==========================================

        private void ConfigureButton(
            Button button,
            string name,
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            button.Name = name;

            button.Text = text;

            button.Location =
                new Point(x, y);

            button.Size =
                new Size(width, height);

            button.BackColor =
                Color.FromArgb(200, 16, 46);

            button.ForeColor = Color.White;

            button.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(163, 13, 37);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(163, 13, 37);

            button.Cursor = Cursors.Hand;

            button.UseVisualStyleBackColor = false;
        }
    }
}
