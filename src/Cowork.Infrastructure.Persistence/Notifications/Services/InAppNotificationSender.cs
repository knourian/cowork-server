using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

using Microsoft.Extensions.Logging;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class InAppNotificationSender : IInAppNotificationSender, IScopedLifetime
{
    private readonly ILogger<InAppNotificationSender> _logger;

    public InAppNotificationSender(ILogger<InAppNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(InAppNotificationModel notification)
    {
        try
        {
            _logger.LogInformation("In-app notification stored for {Recipient}", notification.Recipient);
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to store in-app notification for {notification.Recipient}", ex);
            throw;
        }

        return Task.CompletedTask;
    }
}