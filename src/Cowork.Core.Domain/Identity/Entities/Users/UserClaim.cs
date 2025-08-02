using Microsoft.AspNetCore.Identity;

namespace CoWork.Core.Domain.Identity.Entities.Users;

public class UserClaim : IdentityUserClaim<long>
{
    public virtual User User { get; set; }
}