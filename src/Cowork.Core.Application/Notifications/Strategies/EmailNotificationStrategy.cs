using Microsoft.Extensions.Logging;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Events.Contracts;
using CoWork.Framework.Events.Models;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Core.Application.Notifications.Strategies;
public class EmailNotificationStrategy : INotificationEventStrategy, IScopedLifetime
{
    private readonly IEmailNotificationSender _emailSender;
    private readonly ILogger<EmailNotificationStrategy> _logger;

    public EmailNotificationStrategy(IEmailNotificationSender emailSender, ILogger<EmailNotificationStrategy> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public bool CanHandle(NotificationType notificationType) => notificationType == NotificationType.Email;

    public async Task ProcessAsync(NotificationEvent notificationEvent)
    {
        var emailNotification = new EmailNotificationModel(
            recipient: notificationEvent.Recipient,
            priority: NotificationPriority.Normal,
            subject: "Welcome to Our Platform",
            body: notificationEvent.Message,
            template: "UserRegistrationTemplate"
        );

        await _emailSender.SendAsync(emailNotification);
        _logger.LogInformation("Email notification sent to {Recipient}", notificationEvent.Recipient);
    }
}
