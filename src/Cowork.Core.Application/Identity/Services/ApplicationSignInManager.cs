
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Exceptions;

namespace CoWork.Core.Application.Identity.Services;

public class ApplicationSignInManager :
    SignInManager<User>,
    IApplicationSignInManager, IScopedLifetime
{
    private readonly ILogger<ApplicationSignInManager> _logger;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IOptionsMonitor<SiteSetting> _siteSettings;
    private readonly IApplicationRoleManager _roleManager;
    private readonly ITokenFactoryService _tokenFactoryService;
    private readonly ITokenStore _tokenStore;

    public ApplicationSignInManager(
        IApplicationUserManager userManager,
        IHttpContextAccessor contextAccessor,
        IUserClaimsPrincipalFactory<User> claimsFactory,
        IOptions<IdentityOptions> optionsAccessor,
        ILogger<ApplicationSignInManager> logger,
        IAuthenticationSchemeProvider schemes,
        IUserConfirmation<User> confirmation,
        IOptionsMonitor<SiteSetting> siteSettings,
        IApplicationRoleManager roleManager,
        ITokenFactoryService tokenFactoryService, ITokenStore tokenStore)
        : base((UserManager<User>)userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes,
            confirmation)
    {
        _contextAccessor = contextAccessor ?? throw new ArgumentNullException(nameof(contextAccessor));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _siteSettings = siteSettings;
        _roleManager = roleManager;
        _tokenFactoryService = tokenFactoryService;
        _tokenStore = tokenStore;
    }


    #region BaseClass

    Task<bool> IApplicationSignInManager.IsLockedOut(User user)
    {
        return base.IsLockedOut(user);
    }

    Task<SignInResult> IApplicationSignInManager.LockedOut(User user)
    {
        return base.LockedOut(user);
    }

    Task<SignInResult> IApplicationSignInManager.PreSignInCheck(User user)
    {
        return base.PreSignInCheck(user);
    }

    Task IApplicationSignInManager.ResetLockout(User user)
    {
        return base.ResetLockout(user);
    }

    Task<SignInResult> IApplicationSignInManager.SignInOrTwoFactorAsync(User user, bool isPersistent,
        string loginProvider, bool bypassTwoFactor)
    {
        return base.SignInOrTwoFactorAsync(user, isPersistent, loginProvider, bypassTwoFactor);
    }

    #endregion

    #region CustomMethods

    public bool IsCurrentUserSignedIn()
    {
        var user = _contextAccessor.HttpContext?.User;
        return user != null && IsSignedIn(user);
    }

    public Task<User> ValidateCurrentUserSecurityStampAsync()
    {
        return ValidateSecurityStampAsync(_contextAccessor.HttpContext?.User);
    }

    public async Task<(string AccessToken, string RefreshToken)> SignInAndGenerateJwtToken(User user, string password)
    {
        ArgumentNullException.ThrowIfNull(user);

        var result = await UserManager.CheckPasswordAsync(user, password);

        if (!result)
        {
            throw new UnauthorizedException();
        }

        try
        {
            await SignInAsync(user, false);
            _logger.LogDebug("{User} is signed in", user.UserName);

            var tokenResult = await _tokenFactoryService.CreateJwtTokensAsync(user);
            await _tokenStore.AddUserTokenAsync(user, tokenResult.RefreshTokenSerial, tokenResult.AccessToken, null);
            return (tokenResult.AccessToken, tokenResult.RefreshToken);
        }
        catch (Exception ex)
        {
            _logger.LogException(ex);
            throw;
        }
    }

    #endregion
}