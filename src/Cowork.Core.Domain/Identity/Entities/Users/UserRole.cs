using Microsoft.AspNetCore.Identity;

using CoWork.Core.Domain.Identity.Entities.Roles;

namespace CoWork.Core.Domain.Identity.Entities.Users;

public class UserRole : IdentityUserRole<long>
{
    public virtual User User { get; set; }
    public virtual Role Role { get; set; }
}