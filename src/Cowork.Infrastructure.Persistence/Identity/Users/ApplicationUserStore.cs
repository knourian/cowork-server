using System.Security.Claims;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Identity.Users;

public class ApplicationUserStore :
    UserStore<User, Role, ApplicationDbContext, long, UserClaim, UserRole, UserLogin, UserToken, RoleClaim>,
    IApplicationUserStore, IScopedLifetime
{
    public ApplicationUserStore(ApplicationDbContext context, IdentityErrorDescriber describer = null) : base(context,
        describer)
    {
    }

    protected override UserClaim CreateUserClaim(User user, Claim claim)
    {
        ArgumentNullException.ThrowIfNull(user);

        var userClaim = new UserClaim { UserId = user.Id };
        userClaim.InitializeFromClaim(claim);
        return userClaim;
    }

    protected override UserLogin CreateUserLogin(User user, UserLoginInfo login)
    {
        ArgumentNullException.ThrowIfNull(user);

        ArgumentNullException.ThrowIfNull(login);

        return new UserLogin
        {
            UserId = user.Id,
            ProviderKey = login.ProviderKey,
            LoginProvider = login.LoginProvider,
            ProviderDisplayName = login.ProviderDisplayName
        };
    }

    protected override UserRole CreateUserRole(User user, Role role)
    {
        ArgumentNullException.ThrowIfNull(user);

        ArgumentNullException.ThrowIfNull(role);

        return new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id
        };
    }

    protected override UserToken CreateUserToken(User user, string loginProvider, string name, string value)
    {
        ArgumentNullException.ThrowIfNull(user);

        return new UserToken
        {
            UserId = user.Id,
            LoginProvider = loginProvider,
            Name = name,
            Value = value
        };
    }

    Task IApplicationUserStore.AddUserTokenAsync(UserToken token)
    {
        return base.AddUserTokenAsync(token);
    }

    Task IApplicationUserStore.RemoveUserTokenAsync(UserToken token)
    {
        return base.RemoveUserTokenAsync(token);
    }

    Task<Role> IApplicationUserStore.FindRoleAsync(string normalizedRoleName, CancellationToken cancellationToken)
    {
        return base.FindRoleAsync(normalizedRoleName, cancellationToken);
    }

    Task<UserRole> IApplicationUserStore.FindUserRoleAsync(long userId, long roleId,
        CancellationToken cancellationToken)
    {
        return base.FindUserRoleAsync(userId, roleId, cancellationToken);
    }

    Task<User> IApplicationUserStore.FindUserAsync(long userId, CancellationToken cancellationToken)
    {
        return base.FindUserAsync(userId, cancellationToken);
    }

    Task<UserLogin> IApplicationUserStore.FindUserLoginAsync(long userId, string loginProvider, string providerKey,
        CancellationToken cancellationToken)
    {
        return base.FindUserLoginAsync(userId, loginProvider, providerKey, cancellationToken);
    }

    Task<UserLogin> IApplicationUserStore.FindUserLoginAsync(string loginProvider, string providerKey,
        CancellationToken cancellationToken)
    {
        return base.FindUserLoginAsync(loginProvider, providerKey, cancellationToken);
    }

    Task<UserToken> IApplicationUserStore.FindTokenAsync(User user, string loginProvider, string name,
        CancellationToken cancellationToken)
    {
        return base.FindTokenAsync(user, loginProvider, name, cancellationToken);
    }
}