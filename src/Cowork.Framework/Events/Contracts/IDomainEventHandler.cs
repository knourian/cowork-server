using CoWork.Framework.Events.Base;

namespace CoWork.Framework.Events.Contracts;

/// <summary>
/// Represents a handler for a specific type of domain event.
/// </summary>
/// <typeparam name="TDomainEvent">The type of the domain event.</typeparam>
public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : IDomainEvent
{
    /// <summary>
    /// Handles the specified domain event.
    /// </summary>
    /// <param name="domainEvent">The domain event to handle.</param>
    /// <param name="cancellationToken">A cancellation token for the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
