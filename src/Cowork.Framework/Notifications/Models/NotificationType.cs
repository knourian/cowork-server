namespace CoWork.Framework.Notifications.Models;
[Flags]
public enum NotificationType
{
    Email = 1,
    InApp = 2,
    Sms = 4,
}
