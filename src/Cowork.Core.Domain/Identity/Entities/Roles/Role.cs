using Microsoft.AspNetCore.Identity;

using CoWork.Core.Domain.Base.Entities;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Identity.Entities.Roles;

public class Role : IdentityRole<long>, IEntity
{
    public Role()
    {
    }

    public Role(string name)
        : this()
    {
        Name = name;
    }

    public Role(string name, string description)
        : this(name)
    {
        Description = description;
    }

    public string Description { get; set; }
    public virtual ICollection<UserRole> Users { get; set; }
    public virtual ICollection<RoleClaim> Claims { get; set; }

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