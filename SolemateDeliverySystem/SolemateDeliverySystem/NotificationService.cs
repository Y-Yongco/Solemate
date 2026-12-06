using System;
using System.Linq;

namespace SolemateDeliverySystem
{
    public static class NotificationService
    {
        public static void CreateNotification(
            string title,
            string message,
            string category,
            string referenceNumber = null,
            int? itemId = null,
            int? performedById = null)
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var notif = new Notification
                    {
                        Title = title,
                        Message = message,
                        Category = category,
                        ReferenceNumber = referenceNumber,
                        ItemId = itemId,
                        PerformedById = performedById ?? SessionContext.CurrentUserId,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };

                    db.Notifications.InsertOnSubmit(notif);
                    db.SubmitChanges();
                }
            }
            catch
            {
                // Avoid masking primary transaction results if notification insert fails
            }
        }

        public static int GetUnreadCount()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    return db.Notifications.Count(n => !n.IsRead);
                }
            }
            catch
            {
                return 0;
            }
        }
    }
}