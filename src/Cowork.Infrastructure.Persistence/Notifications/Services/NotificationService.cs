using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

using Microsoft.Extensions.Logging;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class NotificationService : INotificationService, IScopedLifetime
{
    private readonly IEmailNotificationSender _emailNotificationSender;
    private readonly IInAppNotificationSender _inAppNotificationSender;
    private readonly ISmsNotificationSender _smsNotificationSender;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IEmailNotificationSender emailNotificationSender,
        IInAppNotificationSender inAppNotificationSender,
        ILogger<NotificationService> logger,
        ISmsNotificationSender smsNotificationSender)
    {
        _emailNotificationSender = emailNotificationSender;
        _inAppNotificationSender = inAppNotificationSender;
        _logger = logger;
        _smsNotificationSender = smsNotificationSender;
    }

    public async Task SendNotificationAsync(NotificationBase notification)
    {
        try
        {
            switch (notification)
            {
                case EmailNotificationModel emailNotification:
                    await _emailNotificationSender.SendAsync(emailNotification);
                    break;
                case SmsNotificationModel smsNotification:
                    await _smsNotificationSender.SendAsync(smsNotification);
                    break;
                case InAppNotificationModel inAppNotification:
                    await _inAppNotificationSender.SendAsync(inAppNotification);
                    break;
                default:
                    _logger.LogWarning("Unsupported notification type: {NotificationType}", notification.GetType());
                    throw new InvalidOperationException("Unsupported notification type.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogException("Error sending notification.", ex);
            throw;
        }
    }
}
