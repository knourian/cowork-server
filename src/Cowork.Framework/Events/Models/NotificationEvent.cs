using CoWork.Framework.Events.Base;
using CoWork.Framework.Notifications.Models;

namespace CoWork.Framework.Events.Models;
public class NotificationEvent : OutboxEventBase
{
    public string Recipient { get; set; }
    public string Message { get; set; }
    public NotificationType Channel { get; set; } // e.g., Email, InApp, SMS

    public override OutboxEventType EventType => OutboxEventType.Notification;

    public override string Serialize()
    {
        return JsonSerializer.Serialize(this);
    }

    public override string ToString()
    {
        return $"Notification Event: {Id} - {Recipient} {Message}";
    }

}
