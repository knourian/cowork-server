using Microsoft.AspNetCore.Identity;

namespace CoWork.Core.Domain.Identity.Entities.Users;

public class UserLogin : IdentityUserLogin<long>
{
    public virtual User User { get; set; }
}