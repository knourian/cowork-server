using CoWork.Core.Domain.Base.Entities;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.Events.Base;

using Microsoft.AspNetCore.Identity;

namespace CoWork.Core.Domain.Identity.Entities.Users;

public class User : IdentityUser<long>, IEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string DisplayName
    {
        get
        {
            var displayName = $"{FirstName} {LastName}";
            return string.IsNullOrWhiteSpace(displayName) ? UserName : displayName;
        }
    }
    public DateTime? DateOfBirth { get; set; }
    public string NationalCode { get; set; }
    public string AvatarUrl { get; set; }
    public string NationalCardUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }

    public DateTimeOffset? LastLoggedIn { get; set; }

    /// <summary>
    ///     every time the user changes his Password,
    ///     or an admin changes his Roles or stat/IsActive,
    ///     create a new `SerialNumber` GUID and store it in the DB.
    /// </summary>
    public string SerialNumber { get; set; } = Guid.NewGuid().ToString("N");

    public virtual ICollection<UserRole> Roles { get; set; }
    public virtual ICollection<UserLogin> Logins { get; set; }
    public virtual ICollection<UserClaim> Claims { get; set; }
    public virtual ICollection<UserToken> UserTokens { get; set; }
    public virtual ICollection<UserOtpCode> UserOtpCodes { get; set; }
    public virtual ICollection<RoomBooking> RoomBookings { get; set; }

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