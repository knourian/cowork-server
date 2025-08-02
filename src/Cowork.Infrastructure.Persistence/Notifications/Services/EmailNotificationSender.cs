using Microsoft.Extensions.Logging;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class EmailNotificationSender : IEmailNotificationSender, IScopedLifetime
{
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailNotificationSender> _logger;

    public EmailNotificationSender(IEmailService emailService, ILogger<EmailNotificationSender> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SendAsync(NotificationBase notification)
    {
        if (notification is not EmailNotificationModel emailNotification)
            throw new ArgumentException("Invalid notification type.", nameof(notification));

        var emailRequest = new EmailRequest
        {
            To = emailNotification.Recipient,
            Subject = emailNotification.Subject,
            Body = emailNotification.Body,
            IsHtml = emailNotification.IsHtml
        };

        try
        {
            await _emailService.SendEmailAsync(emailRequest);
            _logger.LogInformation("Email notification sent to {Recipient}", emailNotification.Recipient);
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to send email notification to {emailNotification.Recipient}", ex);
            throw;
        }
    }
}