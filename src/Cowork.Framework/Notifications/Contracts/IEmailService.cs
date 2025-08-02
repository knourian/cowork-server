using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Notifications.Contracts;
public interface IEmailService
{
    Task SendEmailAsync(EmailRequest emailRequest);
}
