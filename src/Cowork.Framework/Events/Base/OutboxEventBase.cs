namespace CoWork.Framework.Events.Base;
public abstract class OutboxEventBase
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public abstract OutboxEventType EventType { get; }

    protected OutboxEventBase()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public abstract string Serialize(); // Convert event to JSON
}
