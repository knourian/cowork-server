using CoWork.Framework.Events.Base;

namespace CoWork.Framework.Events.Models;
public class RecordEvent : OutboxEventBase
{
    public string EntityName { get; set; }
    public string Data { get; set; } // JSON representation of the entity
    public string Action { get; set; } // e.g., Create, Update, Delete

    public override OutboxEventType EventType => OutboxEventType.RecordEvent;

    public override string Serialize()
    {
        return JsonSerializer.Serialize(this);
    }

    public override string ToString()
    {
        return $"Record Event: {Id} - {EntityName}";
    }
}