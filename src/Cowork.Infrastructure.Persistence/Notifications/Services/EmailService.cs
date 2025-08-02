using MailKit.Net.Smtp;
using MailKit.Security;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using MimeKit;

using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Services;
public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(EmailRequest emailRequest)
    {
        using var client = new SmtpClient();
        try
        {
            await ConnectClientAsync(client);
            var message = CreateEmailMessage(emailRequest);
            await SendEmailMessageAsync(client, message);
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to send email to {emailRequest.To}", ex);
            throw;
        }
        finally
        {
            await DisconnectClientAsync(client);
        }
    }

    private async Task ConnectClientAsync(SmtpClient client)
    {
        await client.ConnectAsync(_settings.SmtpServer, _settings.Port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_settings.Username, _settings.Password);
    }

    private static async Task DisconnectClientAsync(SmtpClient client)
    {
        if (client.IsConnected)
        {
            await client.DisconnectAsync(true);
        }
    }

    private MimeMessage CreateEmailMessage(EmailRequest emailRequest)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.Username));
        message.To.Add(new MailboxAddress("", emailRequest.To));
        message.Subject = emailRequest.Subject;

        var builder = new BodyBuilder
        {
            HtmlBody = emailRequest.IsHtml ? emailRequest.Body : null,
            TextBody = !emailRequest.IsHtml ? emailRequest.Body : null
        };
        message.Body = builder.ToMessageBody();

        return message;
    }

    private async Task SendEmailMessageAsync(SmtpClient client, MimeMessage message)
    {
        await client.SendAsync(message);
        _logger.LogInformation("Email sent to {Recipient}", message.To.ToString());
    }
}
