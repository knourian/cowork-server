namespace CoWork.Framework.Notifications.Models;
public class EmailNotificationModel : NotificationBase
{
    public EmailNotificationModel(string recipient, NotificationPriority priority, string subject, string body, string template, bool isHtml = true)
        : base(recipient, priority)
    {
        Subject = subject;
        Body = body;
        Template = template;
        IsHtml = isHtml;
        Type = NotificationType.Email;
    }

    public string Subject { get; set; }
    public string Body { get; set; }
    public string Template { get; set; }
    public bool IsHtml { get; set; }
}
