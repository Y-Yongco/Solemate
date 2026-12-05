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
            ConfigureRoleAccess();
            RefreshSummary();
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
                    int totalItems = db.Items.Count();
                    int lowStockCount = db.Items.Count(i => i.CurrentStockQty <= i.RestockThreshold);
                    int totalTx = db.InventoryTransactions.Count();

                    lblStats.Text = string.Format(
                        "Items: {0}   |   At/Below Reorder Level: {1}   |   Transactions: {2}",
                        totalItems, lowStockCount, totalTx);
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
            using (var f = new NotificationsForm()) { f.ShowDialog(); }
            RefreshSummary();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            using (var f = new InventoryListForm()) { f.ShowDialog(); }
            RefreshSummary();
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            using (var f = new StockInForm()) { f.ShowDialog(); }
            RefreshSummary();
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            using (var f = new StockOutForm()) { f.ShowDialog(); }
            RefreshSummary();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (var f = new TransactionHistoryForm()) { f.ShowDialog(); }
            RefreshSummary();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}