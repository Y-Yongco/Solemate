using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public partial class DeliveryNotificationsForm : Form
    {
        public DeliveryNotificationsForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var rows = db.Notifications
                        .OrderByDescending(n => n.CreatedAt)
                        .Select(n => new
                        {
                            n.NotificationId,
                            n.Title,
                            n.Message,
                            n.Category,
                            n.ReferenceNumber,
                            n.IsRead,
                            n.CreatedAt
                        })
                        .ToList();

                    dgvNotifications.DataSource = rows;
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Load Notifications Error");
            }
        }

        private void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    foreach (var n in db.Notifications.Where(x => !x.IsRead))
                    {
                        n.IsRead = true;
                    }
                    db.SubmitChanges();
                }
                LoadNotifications();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Mark Notifications Read Error");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}