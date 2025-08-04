using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Notifications.Contracts;
public interface IInAppNotificationSender
{
    Task SendAsync(InAppNotificationModel notification);
}