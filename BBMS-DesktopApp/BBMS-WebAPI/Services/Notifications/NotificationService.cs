using System;
using System.Data;
using BBMS_Business;

namespace BBMS_WebAPI.Services.Notifications;

public sealed class NotificationService : INotificationService
{
    public (object Response, int StatusCode) GetNotifications(int mobileUserID)
    {
        try
        {
            var notifications = clsNotification.GetNotificationsByMobileUserID(mobileUserID);
            var notificationList = new List<object>();

            foreach (DataRow row in notifications.Rows)
            {
                notificationList.Add(new
                {
                    notificationID = (int)row["NotificationID"],
                    title = row["Title"].ToString(),
                    message = row["Message"].ToString(),
                    notificationType = row["NotificationType"].ToString(),
                    isRead = (bool)row["IsRead"],
                    createdDate = ((DateTime)row["CreatedDate"]).ToString("yyyy-MM-ddTHH:mm:ss"),
                    transfusionID = row["TransfusionID"] != DBNull.Value ? (int?)row["TransfusionID"] : null,
                    donationID = row["DonationID"] != DBNull.Value ? (int?)row["DonationID"] : null
                });
            }

            return (new { notifications = notificationList }, 200);
        }
        catch (Exception ex)
        {
            return (new { message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) MarkAsRead(int notificationID)
    {
        try
        {
            var notification = clsNotification.Find(notificationID);
            if (notification == null)
            {
                return (new { success = false, message = "Notification not found" }, 404);
            }

            if (notification.MarkAsRead())
            {
                return (new { success = true, message = "Notification marked as read" }, 200);
            }

            return (new { success = false, message = "Failed to mark notification as read" }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) ClearAllNotifications(int mobileUserID)
    {
        try
        {
            if (clsNotification.DeleteAll(mobileUserID))
            {
                return (new { success = true, message = "All notifications cleared" }, 200);
            }

            return (new { success = false, message = "Failed to clear notifications" }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }
}

