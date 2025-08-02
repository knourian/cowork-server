using Microsoft.Extensions.Logging;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class InAppNotificationSender : IInAppNotificationSender, IScopedLifetime
{
    private readonly ILogger<InAppNotificationSender> _logger;

    public InAppNotificationSender(ILogger<InAppNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(NotificationBase notification)
    {
        if (notification is not InAppNotificationModel inAppNotification)
            throw new ArgumentException("Invalid notification type.", nameof(notification));

        try
        {
            _logger.LogInformation("In-app notification stored for {Recipient}", inAppNotification.Recipient);
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to store in-app notification for {inAppNotification.Recipient}", ex);
            throw;
        }

        return Task.CompletedTask;
    }
}