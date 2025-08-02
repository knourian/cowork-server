using CoWork.Framework.Events.Base;

namespace CoWork.Framework.Events.Contracts;
public interface IDomainEventPublisher
{
    Task Publish<TDomainEvent>(TDomainEvent domainEvent) where TDomainEvent : IDomainEvent;
}