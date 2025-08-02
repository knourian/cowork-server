using Microsoft.AspNetCore.Identity;

using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Identity.Entities.Users;

public class UserToken : IdentityUserToken<long>, IEntity
{
    public long Id { get; set; }
    public string AccessTokenHash { get; set; }

    public DateTimeOffset AccessTokenExpiresDateTime { get; set; }

    public string RefreshTokenIdHash { get; set; } = default!;

    public string RefreshTokenIdHashSource { get; set; }

    public DateTimeOffset RefreshTokenExpiresDateTime { get; set; }
    public virtual User User { get; set; }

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