using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Notifications.Contracts;
public interface ISmsNotificationSender
{
    Task SendAsync(SmsNotificationModel notification);
}
