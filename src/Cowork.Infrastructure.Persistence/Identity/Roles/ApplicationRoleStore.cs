using System.Security.Claims;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Identity.Roles;

public class ApplicationRoleStore :
    RoleStore<Role, ApplicationDbContext, long, UserRole, RoleClaim>,
    IApplicationRoleStore, IScopedLifetime
{
    public ApplicationRoleStore(ApplicationDbContext context, IdentityErrorDescriber describer = null) : base(context,
        describer)
    {
    }

    protected override RoleClaim CreateRoleClaim(Role role, Claim claim)
    {
        if (role == null)
        {
            throw new ArgumentNullException(nameof(role));
        }

        if (claim == null)
        {
            throw new ArgumentNullException(nameof(claim));
        }

        return new RoleClaim
        {
            RoleId = role.Id,
            ClaimType = claim.Type,
            ClaimValue = claim.Value
        };
    }
}