using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Base.Entities;

public abstract class BaseEntity<TKey> : IEntity,
    IEqualityComparer<BaseEntity<TKey>> where TKey : IEquatable<TKey>
{
    [Key] public TKey Id { get; set; }

    public bool Equals(BaseEntity<TKey> x, BaseEntity<TKey> y)
    {
        if (x is null || y is null)
        {
            return false;
        }

        if (x.Id is null || y.Id is null)
        {
            return false;
        }

        return x.Id.Equals(y.Id);
    }

    public int GetHashCode([DisallowNull] BaseEntity<TKey> obj)
    {
        return HashCode.Combine(Id);
    }

    private readonly List<IDomainEvent> _domainEvents = new();

    public List<IDomainEvent> DomainEvents => _domainEvents;

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}