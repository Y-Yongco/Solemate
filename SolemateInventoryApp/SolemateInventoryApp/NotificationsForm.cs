using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class NotificationsForm : Form
    {
        public NotificationsForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            LoadNotifications();
        }

        private void SetLoading(bool isLoading)
        {
            UseWaitCursor = isLoading;
            btnRefresh.Enabled = !isLoading;
            btnMarkRead.Enabled = !isLoading && dgvNotifications.CurrentRow != null;
            btnMarkAllRead.Enabled = !isLoading && dgvNotifications.Rows.Count > 0;
            chkUnreadOnly.Enabled = !isLoading;
        }

        private void LoadNotifications()
        {
            SetLoading(true);
            try
            {
                var rows = NotificationService.GetNotifications(chkUnreadOnly.Checked)
                    .Select(n => new
                    {
                        n.NotificationId,
                        Status = n.StatusLabel,
                        n.Category,
                        n.Title,
                        n.Message,
                        n.ReferenceNumber,
                        n.CreatedAt
                    })
                    .ToList();

                dgvNotifications.DataSource = rows;
                if (dgvNotifications.Columns["NotificationId"] != null)
                {
                    dgvNotifications.Columns["NotificationId"].Visible = false;
                }

                ApplyUnreadRowStyles();

                bool hasRows = rows.Count > 0;
                lblEmptyState.Text = chkUnreadOnly.Checked
                    ? "No unread notifications right now."
                    : "No notifications recorded yet.";
                lblEmptyState.Visible = !hasRows;
                btnMarkRead.Enabled = hasRows && dgvNotifications.CurrentRow != null;
                btnMarkAllRead.Enabled = hasRows;
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Notifications Load Error");
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void ApplyUnreadRowStyles()
        {
            foreach (DataGridViewRow row in dgvNotifications.Rows)
            {
                string status = Convert.ToString(row.Cells["Status"].Value);
                bool unread = string.Equals(status, "Unread", StringComparison.OrdinalIgnoreCase);
                row.DefaultCellStyle.Font = new Font(
                    dgvNotifications.Font,
                    unread ? FontStyle.Bold : FontStyle.Regular);
                row.DefaultCellStyle.BackColor = unread ? ThemeHelper.SoftRedBg : ThemeHelper.WhiteBg;
            }
        }

        private int? GetSelectedNotificationId()
        {
            if (dgvNotifications.CurrentRow == null) return null;
            object val = dgvNotifications.CurrentRow.Cells["NotificationId"].Value;
            if (val == null || val == DBNull.Value) return null;
            return Convert.ToInt32(val);
        }

        private void MarkSelectedAsRead()
        {
            int? id = GetSelectedNotificationId();
            if (!id.HasValue)
            {
                MessageBox.Show("Select a notification first.", "Notifications", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                NotificationService.MarkAsRead(id.Value);
                LoadNotifications();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Update Notification Error");
            }
        }

        private void chkUnreadOnly_CheckedChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void dgvNotifications_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                MarkSelectedAsRead();
            }
        }

        private void btnMarkRead_Click(object sender, EventArgs e)
        {
            MarkSelectedAsRead();
        }

        private void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            try
            {
                NotificationService.MarkAllAsRead();
                LoadNotifications();
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Mark All Read Error");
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

        private void NotificationsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}