using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.AspNetCore.Requests;
using CoWork.Infrastructure.Persistence;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CoWork.Core.Application.Identity.Services;

public class ApplicationRoleManager :
    RoleManager<Role>,
    IApplicationRoleManager, IScopedLifetime
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ILogger<ApplicationRoleManager> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DbSet<User> _users;

    public ApplicationRoleManager(
        IApplicationRoleStore store,
        IEnumerable<IRoleValidator<Role>> roleValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        ILogger<ApplicationRoleManager> logger,
        IHttpContextAccessor contextAccessor,
        IUnitOfWork unitOfWork)
        : base((RoleStore<Role, ApplicationDbContext, long, UserRole, RoleClaim>)store,
            roleValidators,
            keyNormalizer,
            errors,
            logger)
    {
        _contextAccessor = contextAccessor ?? throw new ArgumentNullException(nameof(contextAccessor));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _users = _unitOfWork.GetDbSet<User>();
    }

    public IList<Role> FindCurrentUserRoles()
    {
        var userId = GetCurrentUserId();
        return FindUserRoles(userId);
    }

    public IList<Role> FindUserRoles(long userId)
    {
        var userRolesQuery = from role in Roles
                             from user in role.Users
                             where user.UserId == userId
                             select role;

        return userRolesQuery.OrderBy(x => x.Name).ToList();
    }

    public Task<List<Role>> GetAllCustomRolesAsync()
    {
        return Roles.ToListAsync();
    }

    public IList<RoleAndUsersCountDto> GetAllCustomRolesAndUsersCountList()
    {
        return Roles.Select(role =>
            new RoleAndUsersCountDto
            {
                Role = RoleDto.FromRole(role),
                UsersCount = role.Users.Count()
            }).ToList();
    }

    public async Task<UserRoleListDto> GetPagedApplicationUsersInRoleListAsync(long roleId, int pageNumber,
        int recordsPerPage, string sortByField,
        SortOrder sortOrder, bool showAllUsers)
    {
        var skipRecords = pageNumber * recordsPerPage;

        var roleUserIdsQuery = from role in Roles
                               where role.Id == roleId
                               from user in role.Users
                               select user.UserId;
        var query = _users.Include(user => user.Roles).ThenInclude(x => x.Role)
            .Where(user => roleUserIdsQuery.Contains(user.Id))
            .AsNoTracking();

        if (!showAllUsers)
        {
            query = query.Where(x => x.IsActive);
        }

        switch (sortByField)
        {
            default:
                query = sortOrder == SortOrder.Descending
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id);
                break;
        }

        return new UserRoleListDto
        {
            Users = await query.Skip(skipRecords).Take(recordsPerPage).Select(x => UserDto.FromUser(x)).ToListAsync(),
            Roles = await Roles.Select(x => RoleDto.FromRole(x)).ToListAsync()
        };
    }

    public IList<User> GetApplicationUsersInRole(string roleName)
    {
        var roleUserIdsQuery = from role in Roles
                               where role.Name == roleName
                               from user in role.Users
                               select user.UserId;

        return _unitOfWork.GetDbSet<User>().Where(applicationUser => roleUserIdsQuery.Contains(applicationUser.Id))
            .ToList();
    }

    public IList<Role> GetRolesForCurrentUser()
    {
        var userId = GetCurrentUserId();
        return GetRolesForUser(userId);
    }

    public IList<Role> GetRolesForUser(long userId)
    {
        var roles = FindUserRoles(userId);
        if (roles == null || !roles.Any())
        {
            return new List<Role>();
        }

        return roles.ToList();
    }

    public IList<UserRole> GetUserRolesInRole(string roleName)
    {
        return Roles.Where(role => role.Name == roleName)
            .SelectMany(role => role.Users)
            .ToList();
    }

    public bool IsCurrentUserInRole(string roleName)
    {
        var userId = GetCurrentUserId();
        return IsUserInRole(userId, roleName);
    }

    public bool IsUserInRole(long userId, string roleName)
    {
        var userRolesQuery = from role in Roles
                             where role.Name == roleName
                             from user in role.Users
                             where user.UserId == userId
                             select role;
        var userRole = userRolesQuery.FirstOrDefault();
        return userRole != null;
    }

    public Task<Role> FindRoleIncludeRoleClaimsAsync(long roleId)
    {
        return Roles.Include(x => x.Claims).FirstOrDefaultAsync(x => x.Id == roleId);
    }

    public async Task<IdentityResult> AddOrUpdateRoleClaimsAsync(
        long roleId,
        string roleClaimType,
        IList<string> selectedRoleClaimValues)
    {
        var role = await FindRoleIncludeRoleClaimsAsync(roleId);
        if (role == null)
        {
            _logger.LogDebug("{RoleId} Not found", roleId);
            return IdentityResult.Failed(new IdentityError
            {
                Code = "RoleNotFound",
                Description = "Role Not Found"
            });
        }

        var currentRoleClaimValues = role.Claims.Where(roleClaim =>
                string.Equals(roleClaim.ClaimType, roleClaimType, StringComparison.Ordinal))
            .Select(roleClaim => roleClaim.ClaimValue)
            .ToList();

        selectedRoleClaimValues ??= new List<string>();

        var newClaimValuesToAdd = selectedRoleClaimValues.Except(currentRoleClaimValues).ToList();
        foreach (var claimValue in newClaimValuesToAdd)
        {
            role.Claims.Add(new RoleClaim
            {
                RoleId = role.Id,
                ClaimType = roleClaimType,
                ClaimValue = claimValue
            });
        }

        var removedClaimValues = currentRoleClaimValues.Except(selectedRoleClaimValues).ToList();
        foreach (var claimValue in removedClaimValues)
        {
            var roleClaim = role.Claims.SingleOrDefault(rc =>
                string.Equals(rc.ClaimValue, claimValue, StringComparison.Ordinal) &&
                string.Equals(rc.ClaimType, roleClaimType, StringComparison.Ordinal));
            if (roleClaim != null)
            {
                role.Claims.Remove(roleClaim);
            }
        }

        return await UpdateAsync(role);
    }

    private int GetCurrentUserId()
    {
        return _contextAccessor.HttpContext?.User.Identity?.GetUserId<int>() ?? 0;
    }

    public async Task<bool> EnsureRoleExists(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new ArgumentException("Role name cannot be null or empty.", nameof(role));
        }
        var roleExists = await Roles.AnyAsync(r => r.Name == role);
        if (!roleExists)
        {
            var newRole = new Role(role);
            var result = await CreateAsync(newRole);
            return result.Succeeded;
        }

        return true;
    }
}