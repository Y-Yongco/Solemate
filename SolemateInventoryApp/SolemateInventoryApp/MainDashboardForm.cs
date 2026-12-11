using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class MainDashboardForm : Form
    {
        public MainDashboardForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.ConfigureInventoryWindow(this, 920, 560, 710, 485);
            ConfigureRoleAccess();
            RefreshSummary();
            Activated += delegate { RefreshSummary(); };
            global::SolemateShared.WorkflowRefresh.Attach(this, RefreshSummary);
        }

        private void ConfigureRoleAccess()
        {
            lblSession.Text = string.Format("User: {0} | Role: {1}", SessionContext.CurrentUserName, SessionContext.CurrentRole);

            // Both Admin and Staff access the inventory movement and viewing screens;
            // role-specific actions inside forms check SessionContext.IsAdmin.
            btnInventory.Enabled = true;
            btnStockIn.Enabled = true;
            btnStockOut.Enabled = true;
            btnHistory.Enabled = true;
        }

        private void RefreshSummary()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    int totalItems = db.ExecuteQuery<int>("SELECT COUNT(*) FROM dbo.Items WHERE IsActive=1").Single();
                    int lowStockCount = db.ExecuteQuery<int>("SELECT COUNT(*) FROM dbo.Items WHERE IsActive=1 AND CurrentStockQty<=RestockThreshold").Single();
                    int totalTx = db.InventoryTransactions.Count();

                    lblItemCount.Text = totalItems.ToString("N0");
                    lblLowCount.Text = lowStockCount.ToString("N0");
                    lblLowCount.ForeColor = lowStockCount > 0 ? ThemeHelper.PrimaryRed : ThemeHelper.TextDark;
                    lblMovementCount.Text = totalTx.ToString("N0");
                }

                RefreshNotificationBadge();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Dashboard Refresh Error");
            }
        }

        private void RefreshNotificationBadge()
        {
            try
            {
                int unread = NotificationService.GetUnreadCount();
                btnNotifications.Text = unread > 0
                    ? string.Format("Notifications ({0} Unread)", unread)
                    : "Notifications";
            }
            catch
            {
                btnNotifications.Text = "Notifications";
            }
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            using (var f = new NotificationsForm()) { f.ShowDialog(this); }
            RefreshSummary();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            using (var f = new InventoryListForm()) { f.ShowDialog(this); }
            RefreshSummary();
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            using (var f = new StockInForm()) { f.ShowDialog(this); }
            RefreshSummary();
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            using (var f = new StockOutForm()) { f.ShowDialog(this); }
            RefreshSummary();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (var f = new TransactionHistoryForm()) { f.ShowDialog(this); }
            RefreshSummary();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}