using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Notifications.Contracts;
public interface IEmailNotificationSender
{
    Task SendAsync(EmailNotificationModel notification);
}
