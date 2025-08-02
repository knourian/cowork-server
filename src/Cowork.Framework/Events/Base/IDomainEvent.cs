namespace CoWork.Framework.Events.Base;
/// <summary>
/// Represents a domain event that occurs within the domain.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the date and time when the event occurred.
    /// </summary>
    DateTime OccurredOn { get; }
}
