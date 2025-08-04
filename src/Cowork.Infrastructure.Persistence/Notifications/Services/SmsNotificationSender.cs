
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

using Microsoft.Extensions.Logging;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class SmsNotificationSender : ISmsNotificationSender, IScopedLifetime
{
    private readonly ILogger<SmsNotificationSender> _logger;

    public SmsNotificationSender(ILogger<SmsNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(SmsNotificationModel notification)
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
