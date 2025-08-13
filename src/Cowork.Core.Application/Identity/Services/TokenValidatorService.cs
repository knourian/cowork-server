using System.Security.Claims;

using CoWork.Core.Domain.Identity.Contracts;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CoWork.Core.Application.Identity.Services;

public class TokenValidatorService : ITokenValidatorService
{
    private readonly ITokenStore _tokenStore;
    private readonly IApplicationUserManager _userManager;

    public TokenValidatorService(ITokenStore tokenStore, IApplicationUserManager userManager)
    {
        _tokenStore = tokenStore;
        _userManager = userManager;
    }


    public async Task ValidateAsync(TokenValidatedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
        if (claimsIdentity?.Claims == null || !claimsIdentity.Claims.Any())
        {
            context.Fail("This is not our issued token. It has no claims.");
            return;
        }

        var serialNumberClaim = claimsIdentity.FindFirst(ClaimTypes.SerialNumber);
        if (serialNumberClaim == null)
        {
            context.Fail("This is not our issued token. It has no serial.");
            return;
        }

        var userIdString = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!long.TryParse(userIdString, NumberStyles.Number, CultureInfo.InvariantCulture, out var userId))
        {
            context.Fail("This is not our issued token. It has no user-id.");
            return;
        }

        var user = await _userManager.FindUserByIdAsync(userId);
        if (user == null || !string.Equals(user.SerialNumber, serialNumberClaim.Value, StringComparison.Ordinal))
        {
            // user has changed his/her password/roles/stat
            context.Fail("This token is expired. Please login again.");
        }


        // TODO : Check !user.IsActive

        if (!(context.SecurityToken is JsonWebToken accessToken) ||
            string.IsNullOrWhiteSpace(accessToken.EncodedToken) ||
            !await _tokenStore.IsValidTokenAsync(accessToken.EncodedToken, userId))
        {
            context.Fail("This token is not in our database.");
            return;
        }

        await _userManager.UpdateUserLastActivityDateAsync(userId);
    }
}