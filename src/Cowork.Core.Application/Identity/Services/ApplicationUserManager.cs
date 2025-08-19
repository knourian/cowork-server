using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Dtos.Requests;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.AspNetCore.Requests;
using CoWork.Framework.Contracts;
using CoWork.Infrastructure.Persistence;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CoWork.Core.Application.Identity.Services;

public class ApplicationUserManager :
    UserManager<User>,
    IApplicationUserManager, IScopedLifetime
{
    private readonly ILogger<ApplicationUserManager> _logger;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IUnitOfWork _unitOfWork;

    private readonly DbSet<Role> _roles;
    private readonly DbSet<User> _users;
    private User _currentUserInScope;
    private readonly ICachedService _cache;


    public ApplicationUserManager(
        IApplicationUserStore store,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<User> passwordHasher,
        IEnumerable<IUserValidator<User>> userValidators,
        IEnumerable<IPasswordValidator<User>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<ApplicationUserManager> logger, IHttpContextAccessor contextAccessor, IUnitOfWork uow, ICachedService cache)
        : base(
            (UserStore<User, Role, ApplicationDbContext, long, UserClaim, UserRole, UserLogin, UserToken, RoleClaim>)
            store,
            optionsAccessor, passwordHasher, userValidators,
            passwordValidators, keyNormalizer, errors,
            services, logger
        )
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _contextAccessor = contextAccessor ?? throw new ArgumentNullException(nameof(contextAccessor));

        ArgumentNullException.ThrowIfNull(uow);
        _unitOfWork = uow;
        _users = uow.GetDbSet<User>();
        _roles = uow.GetDbSet<Role>();
        _cache = cache;
    }

    #region Base Class

    string IApplicationUserManager.CreateTwoFactorRecoveryCode()
    {
        return base.CreateTwoFactorRecoveryCode();
    }

    Task<PasswordVerificationResult> IApplicationUserManager.VerifyPasswordAsync(IUserPasswordStore<User> store,
        User user, string password)
    {
        return base.VerifyPasswordAsync(store, user, password);
    }

    public override async Task<IdentityResult> CreateAsync(User user)
    {
        var result = await base.CreateAsync(user);
        if (!result.Succeeded)
        {
            _logger.LogError(result.DumpErrors());
        }

        return result;
    }

    public override async Task<IdentityResult> CreateAsync(User user, string password)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (user.SecurityStamp.IsNullOrEmpty())
        {
            user.SecurityStamp = Guid.NewGuid().ToString();
        }

        var result = await base.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            _logger.LogError(result.DumpErrors());
        }

        return result;
    }

    public override async Task<IdentityResult> UpdateSecurityStampAsync(User user)
    {
        user.SerialNumber = Guid.NewGuid().ToString("N");
        await _unitOfWork.SaveChangesAsync();

        var result = await base.UpdateSecurityStampAsync(user);

        return result;
    }

    #endregion


    #region CustomMethods

    public User FindById(long userId)
    {
        return _users.Find(userId);
    }

    public async Task<User> FindUserByIdAsync(long userId)
    {
        var cacheKey = $"Identity:User:{userId}";
        var cachedUser = await _cache.GetAsync<User>(cacheKey, CancellationToken.None);
        if (cachedUser != null)
        {
            return cachedUser;
        }
        var user = await _users.FindAsync(userId);

        if (user != null)
        {
            await _cache.SetAsync<User>(cacheKey, user, TimeSpan.FromMinutes(15), CancellationToken.None);
        }

        return user;
    }

    public Task<User> FindByIdIncludeUserRolesAsync(long userId)
    {
        return _users.Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Id == userId);
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        return Users.ToListAsync();
    }

    public User GetCurrentUser()
    {
        if (_currentUserInScope != null)
        {
            return _currentUserInScope;
        }

        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return null;
        }

        var userId = long.Parse(currentUserId, NumberStyles.Number, CultureInfo.InvariantCulture);
        return _currentUserInScope = FindById(userId);
    }

    public async Task<User> GetCurrentUserAsync()
    {
        if (_contextAccessor.HttpContext is null)
        {
            return null;
        }

        return _currentUserInScope ??= await GetUserAsync(_contextAccessor.HttpContext.User);
    }

    public string GetCurrentUserId()
    {
        return _contextAccessor.HttpContext?.User.Identity?.GetUserId();
    }

    public long? GetCurrentIntUserId()
    {
        var userId = _contextAccessor.HttpContext?.User.Identity?.GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return null;
        }

        return !long.TryParse(userId, NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
            ? null
            : result;
    }

    IPasswordHasher<User> IApplicationUserManager.PasswordHasher
    {
        get => base.PasswordHasher;
        set => base.PasswordHasher = value;
    }

    IList<IUserValidator<User>> IApplicationUserManager.UserValidators => base.UserValidators;

    IList<IPasswordValidator<User>> IApplicationUserManager.PasswordValidators => base.PasswordValidators;

    IQueryable<User> IApplicationUserManager.Users => base.Users;

    public string GetCurrentUserName()
    {
        return _contextAccessor.HttpContext?.User.Identity?.GetUserName();
    }

    public async Task<bool> HasPasswordAsync(int userId)
    {
        var user = await FindByIdAsync(userId.ToString(CultureInfo.InvariantCulture));
        return user?.PasswordHash != null;
    }

    public async Task<bool> HasPhoneNumberAsync(long userId)
    {
        var user = await FindByIdAsync(userId.ToString(CultureInfo.InvariantCulture));
        return user?.PhoneNumber != null;
    }

    public async Task<UserRoleListDto> GetPagedUsersListAsync(SearchUsersRequest model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var skipRecords = model.PageNumber * model.PageSize;

        var query = _users.Include(x => x.Roles).ThenInclude(x => x.Role).AsNoTracking();

        if (!model.ShowAllUsers)
        {
            query = query.Where(x => x.IsActive == model.UserIsActive);
        }

        if (!string.IsNullOrWhiteSpace(model.TextToFind))
        {
            if (model.IsPartOfEmail)
            {
                query = query.Where(x => x.Email.Contains(model.TextToFind));
            }

            if (model.IsUserId)
            {
                if (int.TryParse(model.TextToFind, NumberStyles.Number, CultureInfo.InvariantCulture, out var userId))
                {
                    query = query.Where(x => x.Id == userId);
                }
            }

            if (model.IsPartOfName)
            {
                query = query.Where(x => x.FirstName.Contains(model.TextToFind));
            }

            if (model.IsPartOfLastName)
            {
                query = query.Where(x => x.LastName.Contains(model.TextToFind));
            }

            if (model.IsPartOfUserName)
            {
                query = query.Where(x => x.UserName.Contains(model.TextToFind));
            }
        }

        if (model.HasEmailConfirmed)
        {
            query = query.Where(x => x.EmailConfirmed);
        }

        if (model.UserIsLockedOut)
        {
            query = query.Where(x => x.LockoutEnd != null);
        }

        query = query.OrderBy(x => x.Id);
        return new UserRoleListDto
        {
            Users = await query.Skip(skipRecords).Take(model.PageSize).Select(x => UserDto.FromUser(x)).ToListAsync(),
            Roles = await _roles.Select(x => RoleDto.FromRole(x)).ToListAsync()
        };
    }

    public async Task<UserRoleListDto> GetPagedUsersListAsync(int pageNumber, int recordsPerPage, string sortByField, SortOrder sortOrder, string search, bool showAllUsers)
    {
        var skipRecords = pageNumber * recordsPerPage;
        var query = _users.Include(x => x.Roles).ThenInclude(x => x.Role).AsNoTracking();

        if (!showAllUsers)
        {
            query = query.Where(x => x.IsActive);
        }

        if (!search.IsNullOrEmpty())
        {
            query = query.Where(x => x.FirstName.Contains(search) || x.LastName.Contains(search) || x.PhoneNumber.Contains(search) || x.Email.Contains(search) || x.NationalCode.Contains(search));
        }

        switch (sortByField)
        {
            case "FirstName":
                query = sortOrder == SortOrder.Descending
                    ? query.OrderByDescending(x => x.FirstName)
                    : query.OrderBy(x => x.FirstName);
                break;
            case "LastName":
                query = sortOrder == SortOrder.Descending
                ? query.OrderByDescending(x => x.LastName)
                : query.OrderBy(x => x.LastName);
                break;

            default:
                query = sortOrder == SortOrder.Descending
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id);
                break;
        }

        return new UserRoleListDto
        {
            Users = await query.Skip(skipRecords).Take(recordsPerPage).Select(x => UserDto.FromUser(x)).ToListAsync(),
            Roles = await _roles.Select(x => RoleDto.FromRole(x)).ToListAsync()
        };
    }

    public async Task<IdentityResult> UpdateUserAndSecurityStampAsync(long userId, Action<User> action)
    {
        var user = await FindByIdIncludeUserRolesAsync(userId);
        if (user == null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "UserNotFound",
                Description = "User Not Found"
            });
        }

        action?.Invoke(user);

        var result = await UpdateAsync(user);
        if (!result.Succeeded)
        {
            return result;
        }

        return await UpdateSecurityStampAsync(user);
    }

    public async Task<IdentityResult> AddOrUpdateUserRolesAsync(long userId, IList<long> selectedRoleIds,
        Action<User> action = null)
    {
        var user = await FindByIdIncludeUserRolesAsync(userId);
        if (user == null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "UserNotFound",
                Description = "User Not Found"
            });
        }

        var currentUserRoleIds = user.Roles.Select(x => x.RoleId).ToList();

        selectedRoleIds ??= new List<long>();

        var newRolesToAdd = selectedRoleIds.Except(currentUserRoleIds).ToList();
        foreach (var roleId in newRolesToAdd)
        {
            user.Roles.Add(new UserRole { RoleId = roleId, UserId = user.Id });
        }

        var removedRoles = currentUserRoleIds.Except(selectedRoleIds).ToList();
        foreach (var roleId in removedRoles)
        {
            var userRole = user.Roles.SingleOrDefault(ur => ur.RoleId == roleId);
            if (userRole != null)
            {
                user.Roles.Remove(userRole);
            }
        }

        action?.Invoke(user);

        var result = await UpdateAsync(user);
        if (!result.Succeeded)
        {
            return result;
        }

        return await UpdateSecurityStampAsync(user);
    }

    Task<IdentityResult> IApplicationUserManager.UpdatePasswordHash(User user, string newPassword,
        bool validatePassword)
    {
        return base.UpdatePasswordHash(user, newPassword, validatePassword);
    }

    public async Task UpdateUserLastActivityDateAsync(long userId)
    {
        var user = await FindUserByIdAsync(userId);
        if (user is null)
        {
            return;
        }

        if (user.LastLoggedIn != null)
        {
            var updateLastActivityDate = TimeSpan.FromMinutes(2);
            var currentUtc = DateTimeOffset.UtcNow;
            var timeElapsed = currentUtc.Subtract(user.LastLoggedIn.Value);
            if (timeElapsed < updateLastActivityDate)
            {
                return;
            }
        }

        user.LastLoggedIn = DateTimeOffset.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<UserDto> GetUserByIdAsync(long userId)
    {
        var user = await _users.Include(x => x.Roles).ThenInclude(x => x.Role).AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null) { return null; }

        return UserDto.FromUser(user);

    }

    public Task<User> FindByPhoneNumber(string phoneNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phoneNumber);
        return _users.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);
    }

    #endregion
}