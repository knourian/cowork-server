using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Notifications.Contracts;
public interface INotificationService
{
    Task SendNotificationAsync(NotificationBase notification);
}
