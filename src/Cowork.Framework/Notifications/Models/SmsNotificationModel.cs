namespace CoWork.Framework.Notifications.Models;
public class SmsNotificationModel : NotificationBase
{
    public SmsNotificationModel(string recipient, NotificationPriority priority, string message) : base(recipient, priority)
    {
        Type = NotificationType.Sms;
        Message = message;
    }

    public string Message { get; set; }
}
