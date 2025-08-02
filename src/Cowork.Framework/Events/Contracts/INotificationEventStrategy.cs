using CoWork.Framework.Events.Models;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Events.Contracts;
public interface INotificationEventStrategy
{
    bool CanHandle(NotificationType notificationType);
    Task ProcessAsync(NotificationEvent notificationEvent);
}