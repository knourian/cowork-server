using Microsoft.AspNetCore.Identity;

namespace CoWork.Core.Domain.Identity.Entities.Roles;

public class RoleClaim : IdentityRoleClaim<long>
{
    public virtual Role Role { get; set; }
}