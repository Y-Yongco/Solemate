using System;
using System.Collections.Generic;
using System.Linq;

namespace SolemateDeliverySystem
{
    public static class NotificationService
    {
        public static void CreateNotification(
            string category,
            string title,
            string message,
            string referenceNumber = null,
            int? itemId = null,
            int? performedById = null,
            string targetRole = null)
        {
            try
            {
                using (var db = new SolemateDataContext())
                {
                    var notif = new Notification
                    {
                        Category = category,
                        Title = title,
                        Message = message,
                        ReferenceNumber = referenceNumber,
                        ItemId = itemId,
                        PerformedById = performedById,
                        TargetRole = targetRole,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };

                    db.Notifications.InsertOnSubmit(notif);
                    db.SubmitChanges();
                }
            }
            catch
            {
                // Keep alert failures non-blocking for core transactions
            }
        }

        public static int GetUnreadCount(string role = null)
        {
            try
            {
                using (var db = new SolemateDataContext())
                {
                    var query = db.Notifications.Where(n => !n.IsRead);

                    if (!string.IsNullOrWhiteSpace(role) && role != "Admin")
                    {
                        query = query.Where(n => n.TargetRole == null || n.TargetRole == role);
                    }

                    return query.Count();
                }
            }
            catch
            {
                return 0;
            }
        }

        public static List<Notification> GetNotifications(string role = null, bool unreadOnly = false)
        {
            using (var db = new SolemateDataContext())
            {
                var query = db.Notifications.AsQueryable();

                if (!string.IsNullOrWhiteSpace(role) && role != "Admin")
                {
                    query = query.Where(n => n.TargetRole == null || n.TargetRole == role);
                }

                if (unreadOnly)
                {
                    query = query.Where(n => !n.IsRead);
                }

                return query.OrderByDescending(n => n.CreatedAt).ToList();
            }
        }

        public static void MarkAsRead(int notificationId)
        {
            using (var db = new SolemateDataContext())
            {
                var item = db.Notifications.FirstOrDefault(n => n.NotificationId == notificationId);
                if (item != null && !item.IsRead)
                {
                    item.IsRead = true;
                    db.SubmitChanges();
                }
            }
        }

        public static void MarkAllAsRead(string role = null)
        {
            using (var db = new SolemateDataContext())
            {
                var query = db.Notifications.Where(n => !n.IsRead);

                if (!string.IsNullOrWhiteSpace(role) && role != "Admin")
                {
                    query = query.Where(n => n.TargetRole == null || n.TargetRole == role);
                }

                foreach (var item in query)
                {
                    item.IsRead = true;
                }

                db.SubmitChanges();
            }
        }
    }
}