using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SolemateSystem
{
    // =====================================================
    // SOLEMATE THEME
    // =====================================================

    public static class Theme
    {
        public static readonly Color Red =
            Color.FromArgb(200, 16, 46);

        public static readonly Color DarkRed =
            Color.FromArgb(163, 13, 37);

        public static readonly Color White = Color.White;

        public static readonly Color Background =
            Color.FromArgb(245, 245, 245);

        public static readonly Color SoftRed =
            Color.FromArgb(255, 240, 242);

        public static readonly Color Text =
            Color.FromArgb(37, 37, 37);

        public static void Setup(
            Form form, string title, int width, int height)
        {
            form.Text = title;
            form.ClientSize = new Size(width, height);
            form.StartPosition =
                FormStartPosition.CenterScreen;

            form.BackColor = White;
            form.Font = new Font("Segoe UI", 10);
            form.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            form.MaximizeBox = false;
        }

        public static Label Label(
            string text, int x, int y,
            int width, int height,
            int fontSize, bool bold)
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
                    bold ? FontStyle.Bold :
                    FontStyle.Regular)
            };
        }

        public static Button Button(
            string text, int x, int y,
            int width, int height)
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
                    "Segoe UI", 10, FontStyle.Bold)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                DarkRed;

            return button;
        }

        public static TextBox TextBox(
            int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static DataGridView Grid(
            int x, int y, int width, int height)
        {
            DataGridView grid = new DataGridView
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
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                EnableHeadersVisualStyles = false
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Red;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 36;

            grid.DefaultCellStyle.SelectionBackColor =
                SoftRed;

            grid.DefaultCellStyle.SelectionForeColor =
                Text;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Background;

            return grid;
        }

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

        public static void Success(string message)
        {
            MessageBox.Show(
                message,
                "Solemate System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public static int SelectedId(DataGridView grid)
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

    // =====================================================
    // LOGIN FORM
    // =====================================================

    public class FrmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;

        public FrmLogin()
        {
            Theme.Setup(
                this, "Solemate - Login", 900, 550);

            Panel leftPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(360, 550),
                BackColor = Theme.Red
            };

            Label brand = Theme.Label(
                "SOLEMATE",
                35, 110, 290, 55, 30, true);

            brand.ForeColor = Color.White;

            Label heading = Theme.Label(
                "Requisition\nManagement System",
                35, 180, 290, 100, 22, true);

            heading.ForeColor = Color.White;

            Label description = Theme.Label(
                "Manage requests, inventory and " +
                "approvals in one place.",
                35, 300, 280, 80, 12, false);

            description.ForeColor = Color.White;

            Label footer = Theme.Label(
                "INTERNAL MANAGEMENT PORTAL",
                35, 490, 290, 30, 9, true);

            footer.ForeColor = Color.White;

            leftPanel.Controls.AddRange(
                new Control[]
                {
                    brand, heading, description, footer
                });

            Controls.Add(leftPanel);

            Controls.Add(Theme.Label(
                "Welcome back!",
                420, 55, 420, 55, 28, true));

            Controls.Add(Theme.Label(
                "Sign in to your account.",
                420, 115, 420, 30, 12, false));

            Controls.Add(Theme.Label(
                "Username",
                420, 170, 400, 25, 11, true));

            txtUsername = Theme.TextBox(
                420, 200, 420);

            Controls.Add(txtUsername);

            Controls.Add(Theme.Label(
                "Password",
                420, 250, 400, 25, 11, true));

            txtPassword = Theme.TextBox(
                420, 280, 420);

            txtPassword.UseSystemPasswordChar = true;

            Controls.Add(txtPassword);

            CheckBox showPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(420, 325),
                AutoSize = true
            };

            showPassword.CheckedChanged +=
                (sender, e) =>
                {
                    txtPassword.UseSystemPasswordChar =
                        !showPassword.Checked;
                };

            Controls.Add(showPassword);

            Button btnLogin = Theme.Button(
                "SIGN IN", 420, 370, 420, 48);

            btnLogin.Click += Login;

            Controls.Add(btnLogin);

            Button btnExit = Theme.Button(
                "EXIT", 420, 430, 420, 42);

            btnExit.BackColor = Theme.Background;
            btnExit.ForeColor = Theme.Red;

            btnExit.Click +=
                (sender, e) => Close();

            Controls.Add(btnExit);

            Controls.Add(Theme.Label(
                "Authorized personnel only",
                500, 495, 320, 25, 10, false));

            AcceptButton = btnLogin;
        }

        private void Login(object sender, EventArgs e)
        {
            Theme.Run(() =>
            {
                SessionUser user = Database.Login(
                    txtUsername.Text,
                    txtPassword.Text);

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

                Hide();

                try
                {
                    using (FrmDashboard dashboard =
                        new FrmDashboard(user))
                    {
                        dashboard.ShowDialog();
                    }
                }
                finally
                {
                    txtPassword.Clear();
                    Show();
                    txtUsername.Focus();
                }
            });
        }
    }

    // =====================================================
    // ROLE-BASED DASHBOARD
    // =====================================================

    public class FrmDashboard : Form
    {
        private readonly SessionUser user;

        private DataGridView grid;
        private Label pageTitle;
        private Label summary;

        private Panel actions;
        private Panel sidebar;

        private string currentPage;

        public FrmDashboard(SessionUser session)
        {
            user = session;

            Theme.Setup(
                this,
                "Solemate - " + user.Role + " Dashboard",
                1200, 750);

            BackColor = Theme.Background;

            BuildSidebar();
            BuildContent();

            LoadRequests();
        }

        private void BuildSidebar()
        {
            sidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(240, 750),
                BackColor = Theme.Red
            };

            Label brand = Theme.Label(
                "SOLEMATE",
                20, 25, 210, 45, 24, true);

            brand.ForeColor = Color.White;

            sidebar.Controls.Add(brand);

            Label name = Theme.Label(
                user.FullName,
                20, 85, 205, 45, 11, true);

            name.ForeColor = Color.White;

            sidebar.Controls.Add(name);

            Label role = Theme.Label(
                user.Role.ToUpperInvariant(),
                20, 130, 205, 30, 10, false);

            role.ForeColor = Color.White;

            sidebar.Controls.Add(role);

            int y = 190;

            AddNavigation(
                "Dashboard", y, LoadRequests);

            y += 55;

            if (user.IsAdmin)
            {
                AddNavigation(
                    "Requisitions", y, LoadRequests);

                y += 55;

                AddNavigation(
                    "User Management", y, LoadUsers);

                y += 55;

                AddNavigation(
                    "Restock Requests", y, LoadRestocks);

                y += 55;
            }
            else
            {
                AddNavigation(
                    "New Requisition", y, NewRequest);

                y += 55;

                AddNavigation(
                    "My Requests", y, LoadRequests);

                y += 55;
            }

            AddNavigation(
                "Inventory", y, LoadInventory);

            y += 55;

            AddNavigation(
                "Notifications", y, LoadNotifications);

            y += 55;

            if (user.IsAdmin)
            {
                AddNavigation(
                    "Workflow History", y, LoadHistory);
            }

            AddNavigation(
                "Logout", 680, () => Close());

            Controls.Add(sidebar);
        }

        private void AddNavigation(
            string text, int y, Action action)
        {
            Button button = Theme.Button(
                text, 15, y, 210, 45);

            button.TextAlign =
                ContentAlignment.MiddleLeft;

            button.Padding = new Padding(12, 0, 0, 0);

            button.Click +=
                (sender, e) => Theme.Run(action);

            sidebar.Controls.Add(button);
        }

        private void BuildContent()
        {
            pageTitle = Theme.Label(
                "Dashboard",
                270, 25, 900, 50, 25, true);

            Controls.Add(pageTitle);

            summary = Theme.Label(
                "",
                270, 90, 900, 65, 13, true);

            summary.BackColor = Color.White;
            summary.Padding = new Padding(15);

            Controls.Add(summary);

            grid = Theme.Grid(
                270, 180, 900, 460);

            Controls.Add(grid);

            actions = new Panel
            {
                Location = new Point(270, 660),
                Size = new Size(900, 65)
            };

            Controls.Add(actions);
        }

        private void SetPage(
            string title, string description)
        {
            currentPage = title;
            pageTitle.Text = title;
            summary.Text = description;
            actions.Controls.Clear();
            grid.DataSource = null;
        }

        private void AddAction(
            string text, int x, Action action)
        {
            Button button = Theme.Button(
                text, x, 5, 165, 45);

            button.Click +=
                (sender, e) => Theme.Run(action);

            actions.Controls.Add(button);
        }

        private void LoadRequests()
        {
            DataTable data = Database.GetRequests(user);

            int pending = data.AsEnumerable()
                .Count(r =>
                    Convert.ToString(r["Approval"])
                    == "Pending");

            int approved = data.AsEnumerable()
                .Count(r =>
                    Convert.ToString(r["Approval"])
                    == "Approved");

            int revision = data.AsEnumerable()
                .Count(r =>
                    Convert.ToString(r["Approval"])
                    == "ReturnedForRevision");

            SetPage(
                user.IsAdmin ?
                    "Requisition Dashboard" :
                    "My Requisitions",

                "Pending: " + pending +
                "       Approved: " + approved +
                "       For Revision: " + revision);

            grid.DataSource = data;

            if (grid.Columns.Contains("ItemId"))
                grid.Columns["ItemId"].Visible = false;

            if (user.IsAdmin)
            {
                AddAction("Approve", 0, ApproveRequest);
                AddAction("Return for Revision",
                    175, ReturnRequest);
            }
            else
            {
                AddAction("New Requisition",
                    0, NewRequest);

                AddAction("Revise Request",
                    175, ReviseRequest);
            }

            AddAction("Refresh", 350, LoadRequests);
        }

        private void NewRequest()
        {
            using (FrmRequisition form =
                new FrmRequisition(user))
            {
                form.ShowDialog();
            }

            LoadRequests();
        }

        private void ReviseRequest()
        {
            int id = Theme.SelectedId(grid);

            DataGridViewRow row = grid.CurrentRow;

            string status = Convert.ToString(
                row.Cells["Approval"].Value);

            if (status != "ReturnedForRevision")
            {
                throw new Exception(
                    "Only returned requests can be revised.");
            }

            int itemId = Convert.ToInt32(
                row.Cells["ItemId"].Value);

            int quantity = Convert.ToInt32(
                row.Cells["Quantity"].Value);

            string reason = Convert.ToString(
                row.Cells["Reason"].Value);

            using (FrmRequisition form =
                new FrmRequisition(
                    user, id, itemId, quantity, reason))
            {
                form.ShowDialog();
            }

            LoadRequests();
        }

        private void ApproveRequest()
        {
            int id = Theme.SelectedId(grid);

            DialogResult result = MessageBox.Show(
                "Approve this requisition?\n\n" +
                "Available inventory will be checked " +
                "and the release recorded automatically " +
                "if sufficient stock exists.",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Database.ReviewRequisition(
                user, id, true, "");

            Theme.Success("Requisition processed.");

            LoadRequests();
        }

        private void ReturnRequest()
        {
            int id = Theme.SelectedId(grid);

            using (FrmRemarks form = new FrmRemarks())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Database.ReviewRequisition(
                        user, id, false, form.Remarks);

                    Theme.Success(
                        "Request returned for revision.");
                }
            }

            LoadRequests();
        }

        private void LoadUsers()
        {
            SetPage(
                "User Management",
                "Manage authorized system accounts.");

            grid.DataSource = Database.GetUsers(user);

            AddAction("Create Account", 0, () =>
            {
                using (FrmUserManagement form =
                    new FrmUserManagement(user))
                {
                    form.ShowDialog();
                }

                LoadUsers();
            });

            AddAction("Refresh", 175, LoadUsers);
        }

        private void LoadInventory()
        {
            SetPage(
                "Inventory",
                "Monitor available inventory stock.");

            grid.DataSource = Database.GetInventory()
                .Select(item => new
                {
                    ID = item.ItemId,
                    Item = item.ItemName,
                    Unit = item.UnitOfMeasure,
                    Stock = item.CurrentStockQty,
                    Threshold = item.RestockThreshold
                })
                .ToList();

            AddAction("Refresh", 0, LoadInventory);
        }

        private void LoadRestocks()
        {
            SetPage(
                "Restock Requests",
                "Monitor and receive required restocks.");

            grid.DataSource =
                Database.GetRestocks(user);

            AddAction("Receive Stock", 0, () =>
            {
                int id = Theme.SelectedId(grid);

                using (FrmRestock form =
                    new FrmRestock(user, id))
                {
                    form.ShowDialog();
                }

                LoadRestocks();
            });

            AddAction("Refresh", 175, LoadRestocks);
        }

        private void LoadNotifications()
        {
            SetPage(
                "Notifications",
                "View your requisition updates.");

            grid.DataSource =
                Database.GetNotifications(user);

            AddAction(
                "Refresh", 0, LoadNotifications);
        }

        private void LoadHistory()
        {
            SetPage(
                "Workflow History",
                "Review recorded system activities.");

            grid.DataSource =
                Database.GetWorkflowLogs(user);

            AddAction("Refresh", 0, LoadHistory);
        }
    }

    // =====================================================
    // CREATE USER ACCOUNT FORM
    // =====================================================

    public class FrmUserManagement : Form
    {
        private TextBox txtName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private ComboBox cmbRole;

        private readonly SessionUser user;

        public FrmUserManagement(SessionUser session)
        {
            user = session;

            Theme.Setup(
                this, "Solemate - Create Account",
                520, 560);

            Controls.Add(Theme.Label(
                "Create User Account",
                30, 20, 460, 45, 23, true));

            Controls.Add(Theme.Label(
                "Full Name",
                30, 85, 460, 25, 11, true));

            txtName = Theme.TextBox(30, 115, 460);
            Controls.Add(txtName);

            Controls.Add(Theme.Label(
                "Username",
                30, 155, 460, 25, 11, true));

            txtUsername = Theme.TextBox(30, 185, 460);
            Controls.Add(txtUsername);

            Controls.Add(Theme.Label(
                "Password",
                30, 225, 460, 25, 11, true));

            txtPassword = Theme.TextBox(30, 255, 460);
            txtPassword.UseSystemPasswordChar = true;
            Controls.Add(txtPassword);

            Controls.Add(Theme.Label(
                "Confirm Password",
                30, 295, 460, 25, 11, true));

            txtConfirm = Theme.TextBox(30, 325, 460);
            txtConfirm.UseSystemPasswordChar = true;
            Controls.Add(txtConfirm);

            Controls.Add(Theme.Label(
                "User Role",
                30, 365, 460, 25, 11, true));

            cmbRole = new ComboBox
            {
                Location = new Point(30, 395),
                Width = 460,
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cmbRole.Items.AddRange(
                new object[] { "Admin", "Staff" });

            cmbRole.SelectedIndex = 2;

            Controls.Add(cmbRole);

            Button save = Theme.Button(
                "CREATE ACCOUNT", 30, 465, 460, 48);

            save.Click += (sender, e) =>
                Theme.Run(() =>
                {
                    if (txtPassword.Text != txtConfirm.Text)
                    {
                        throw new Exception(
                            "Passwords do not match.");
                    }

                    Database.CreateAccount(
                        user,
                        txtName.Text,
                        txtUsername.Text,
                        txtPassword.Text,
                        cmbRole.Text);

                    Theme.Success(
                        "Account created successfully.");

                    Close();
                });

            Controls.Add(save);
        }
    }

    // =====================================================
    // CREATE / REVISE REQUISITION FORM
    // =====================================================

    public class FrmRequisition : Form
    {
        private readonly SessionUser user;
        private readonly int requisitionId;

        private ComboBox cmbItem;
        private NumericUpDown numQuantity;
        private TextBox txtReason;

        public FrmRequisition(SessionUser session)
            : this(session, 0, 0, 1, "")
        {
        }

        public FrmRequisition(
            SessionUser session,
            int id,
            int itemId,
            int quantity,
            string reason)
        {
            user = session;
            requisitionId = id;

            Theme.Setup(
                this, "Solemate - Requisition",
                600, 550);

            Controls.Add(Theme.Label(
                id == 0 ?
                    "New Requisition" :
                    "Revise Requisition",
                30, 20, 540, 45, 23, true));

            Controls.Add(Theme.Label(
                "Requested by: " + user.FullName,
                30, 80, 540, 30, 11, false));

            Controls.Add(Theme.Label(
                "Item",
                30, 130, 540, 25, 11, true));

            cmbItem = new ComboBox
            {
                Location = new Point(30, 160),
                Width = 540,
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cmbItem.DisplayMember = "ItemName";
            cmbItem.ValueMember = "ItemId";
            cmbItem.DataSource = Database.GetInventory();

            if (itemId > 0)
                cmbItem.SelectedValue = itemId;

            Controls.Add(cmbItem);

            Controls.Add(Theme.Label(
                "Quantity Requested",
                30, 205, 540, 25, 11, true));

            numQuantity = new NumericUpDown
            {
                Location = new Point(30, 235),
                Width = 540,
                Minimum = 1,
                Maximum = int.MaxValue,
                Value = Math.Max(1, quantity)
            };

            Controls.Add(numQuantity);

            Controls.Add(Theme.Label(
                "Reason for Request",
                30, 280, 540, 25, 11, true));

            txtReason = Theme.TextBox(30, 310, 540);
            txtReason.Multiline = true;
            txtReason.Height = 120;
            txtReason.MaxLength = 255;
            txtReason.Text = reason;

            Controls.Add(txtReason);

            Button submit = Theme.Button(
                "SUBMIT REQUISITION",
                30, 465, 540, 48);

            submit.Click += (sender, e) =>
                Theme.Run(() =>
                {
                    if (cmbItem.SelectedValue == null)
                    {
                        throw new Exception(
                            "Please select an inventory item.");
                    }

                    int selectedItem =
                        Convert.ToInt32(
                            cmbItem.SelectedValue);

                    int requestedQuantity =
                        Convert.ToInt32(numQuantity.Value);

                    if (requisitionId == 0)
                    {
                        Database.CreateRequisition(
                            user,
                            selectedItem,
                            requestedQuantity,
                            txtReason.Text);
                    }
                    else
                    {
                        Database.ReviseRequisition(
                            user,
                            requisitionId,
                            selectedItem,
                            requestedQuantity,
                            txtReason.Text);
                    }

                    Theme.Success(
                        "Requisition submitted successfully.");

                    Close();
                });

            Controls.Add(submit);
        }
    }

    // =====================================================
    // RETURN FOR REVISION FORM
    // =====================================================

    public class FrmRemarks : Form
    {
        private TextBox txtRemarks;

        public string Remarks
        {
            get { return txtRemarks.Text.Trim(); }
        }

        public FrmRemarks()
        {
            Theme.Setup(
                this, "Return for Revision", 500, 330);

            Controls.Add(Theme.Label(
                "Return for Revision",
                25, 20, 450, 45, 21, true));

            Controls.Add(Theme.Label(
                "Explain why the request needs revision.",
                25, 75, 450, 35, 11, false));

            txtRemarks = Theme.TextBox(25, 115, 450);
            txtRemarks.Multiline = true;
            txtRemarks.Height = 110;
            txtRemarks.MaxLength = 255;

            Controls.Add(txtRemarks);

            Button confirm = Theme.Button(
                "CONFIRM RETURN", 25, 250, 450, 45);

            confirm.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(Remarks))
                {
                    MessageBox.Show(
                        "Please enter your remarks.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(confirm);
        }
    }

    // =====================================================
    // RECEIVE RESTOCK FORM
    // =====================================================

    public class FrmRestock : Form
    {
        private NumericUpDown numReceived;

        public FrmRestock(
            SessionUser user, int restockId)
        {
            Theme.Setup(
                this, "Solemate - Receive Stock",
                500, 300);

            Controls.Add(Theme.Label(
                "Receive Restock",
                25, 20, 450, 45, 23, true));

            Controls.Add(Theme.Label(
                "Restock ID: " + restockId,
                25, 75, 450, 30, 11, false));

            Controls.Add(Theme.Label(
                "Actual Quantity Received",
                25, 120, 450, 30, 11, true));

            numReceived = new NumericUpDown
            {
                Location = new Point(25, 155),
                Width = 450,
                Minimum = 1,
                Maximum = int.MaxValue,
                Value = 1
            };

            Controls.Add(numReceived);

            Button receive = Theme.Button(
                "CONFIRM RECEIPT",
                25, 220, 450, 45);

            receive.Click += (sender, e) =>
                Theme.Run(() =>
                {
                    Database.CompleteRestock(
                        user,
                        restockId,
                        Convert.ToInt32(numReceived.Value));

                    Theme.Success(
                        "Received stock recorded successfully.");

                    Close();
                });

            Controls.Add(receive);
        }
    }
}
