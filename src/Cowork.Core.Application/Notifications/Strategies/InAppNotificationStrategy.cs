using Microsoft.Extensions.Logging;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Events.Contracts;
using CoWork.Framework.Events.Models;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Core.Application.Notifications.Strategies;
public class InAppNotificationStrategy : INotificationEventStrategy, IScopedLifetime
{
    private readonly IInAppNotificationSender _inAppSender;
    private readonly ILogger<InAppNotificationStrategy> _logger;

    public InAppNotificationStrategy(IInAppNotificationSender inAppSender, ILogger<InAppNotificationStrategy> logger)
    {
        _inAppSender = inAppSender;
        _logger = logger;
    }

    public bool CanHandle(NotificationType notificationType) => notificationType == NotificationType.InApp;

    public async Task ProcessAsync(NotificationEvent notificationEvent)
    {
        var inAppNotification = new InAppNotificationModel(
            recipient: notificationEvent.Recipient,
            priority: NotificationPriority.Normal,
            title: "New Notification",
            message: notificationEvent.Message
        );

        await _inAppSender.SendAsync(inAppNotification);
        _logger.LogInformation("In-app notification sent to {Recipient}", notificationEvent.Recipient);
    }
}
