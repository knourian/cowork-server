using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Base.Entities;

public interface IEntity
{
    List<IDomainEvent> DomainEvents { get; }
    void AddDomainEvent(IDomainEvent domainEvent);
    void ClearDomainEvents();
}