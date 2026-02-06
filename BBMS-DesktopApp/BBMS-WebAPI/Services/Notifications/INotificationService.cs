namespace BBMS_WebAPI.Services.Notifications;

public interface INotificationService
{
    (object Response, int StatusCode) GetNotifications(int mobileUserID);

    (object Response, int StatusCode) MarkAsRead(int notificationID);

    (object Response, int StatusCode) ClearAllNotifications(int mobileUserID);
}

