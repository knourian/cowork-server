namespace CoWork.Framework.Notifications.Models;
public abstract class NotificationBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Recipient { get; set; }         // Email or User ID
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public NotificationPriority Priority { get; set; }          // High, Normal, Low
    public NotificationType Type { get; set; }

    protected NotificationBase(string recipient, NotificationPriority priority)
    {
        Recipient = recipient;
        Priority = priority;
    }
}
