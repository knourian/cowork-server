using CoWork.Framework.Events.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Processors;
public class NotificationEventStrategyFactory
{
    private readonly IEnumerable<INotificationEventStrategy> _strategies;

    public NotificationEventStrategyFactory(IEnumerable<INotificationEventStrategy> strategies)
    {
        _strategies = strategies;
    }

    public INotificationEventStrategy GetStrategy(NotificationType notificationType)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(notificationType));
        return strategy ?? throw new NotSupportedException($"No strategy found for notification type: {notificationType}");
    }
}