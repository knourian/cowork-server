using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Notifications.Entities;
public class OutboxEvent : BaseEntity<Guid>
{
    public OutboxEvent(OutboxEventType type, string payload) : this()
    {
        Type = type;
        Payload = payload;
        Status = OutboxEventStatus.Pending;
    }

    private OutboxEvent()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public OutboxEventType Type { get; set; }
    public string Payload { get; set; } // JSON Serialized Data
    public OutboxEventStatus Status { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public string ErrorMessage { get; set; }
}
