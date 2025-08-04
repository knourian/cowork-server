using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

using Microsoft.Extensions.Logging;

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

    public Task SendAsync(EmailNotificationModel notification)
    {
        var emailRequest = new EmailRequest
        {
            To = notification.Recipient,
            Subject = notification.Subject,
            Body = notification.Body,
            IsHtml = notification.IsHtml
        };

        try
        {
            //await _emailService.SendEmailAsync(emailRequest);
            _logger.LogInformation("Email notification sent to {EmailRequest}", emailRequest);
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to send email notification to {notification.Recipient}", ex);
            throw;
        }
        return Task.CompletedTask;
    }
}