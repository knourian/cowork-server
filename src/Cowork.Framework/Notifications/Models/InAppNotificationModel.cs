namespace CoWork.Framework.Notifications.Models;
public class InAppNotificationModel : NotificationBase
{
    public InAppNotificationModel(string recipient,
                                  NotificationPriority priority,
                                  string title,
                                  string message,
                                  NotificationStatus status = NotificationStatus.Unread) : base(recipient, priority)
    {
        Title = title;
        Message = message;
        Status = status;
        Type = NotificationType.InApp;
    }

    public string Title { get; set; }
    public string Message { get; set; }
    public NotificationStatus Status { get; set; }
}
