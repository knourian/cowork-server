using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Core.Domain.Notifications.Entities;
public class EmailNotification : BaseEntity<Guid>
{
    public EmailNotification(string recipient, string subject, string body, string template, NotificationPriority priority, bool isHtml)
    {
        Recipient = recipient;
        Subject = subject;
        Body = body;
        Template = template;
        Priority = priority;
        IsHtml = isHtml;
    }

    private EmailNotification()
    {
    }

    public string Recipient { get; set; }      // Email address
    public string Subject { get; set; }
    public string Body { get; set; }
    public string Template { get; set; }       // Template name or ID
    public NotificationPriority Priority { get; set; }
    public bool IsHtml { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}