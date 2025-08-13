using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.Helpers;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CoWork.Core.Application.Identity.Services;

public class TokenFactoryService : ITokenFactoryService
{
    private readonly ILogger<TokenFactoryService> _logger;
    private readonly IApplicationRoleManager _roleManager;

    private readonly JwtConfig _config;

    public TokenFactoryService(ILogger<TokenFactoryService> logger, IApplicationRoleManager roleManager,
        IOptionsMonitor<SiteSetting> siteSettings)
    {
        _logger = logger;
        _roleManager = roleManager;
        ArgumentNullException.ThrowIfNull(siteSettings);
        _config = siteSettings.CurrentValue.JwtConfig;
    }


    public async Task<JwtTokensData> CreateJwtTokensAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var (accessToken, claims) = await CreateAccessTokenAsync(user);
        var (refreshTokenValue, refreshTokenSerial) = CreateRefreshToken();
        return new JwtTokensData
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            RefreshTokenSerial = refreshTokenSerial,
            Claims = claims,
        };
    }

    [SuppressMessage("Security", "CA5404:Do not disable token validation checks")]
    public string GetRefreshTokenSerial(string refreshTokenValue)
    {
        if (refreshTokenValue.IsNullOrEmpty())
        {
            throw new ArgumentNullException(nameof(refreshTokenValue));
        }

        ClaimsPrincipal decodedRefreshTokenPrincipal = null;
        try
        {
            decodedRefreshTokenPrincipal = new JwtSecurityTokenHandler().ValidateToken(
                refreshTokenValue,
                new TokenValidationParameters
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config.Secret)),
                    ValidateIssuerSigningKey = true, // verify signature to avoid tampering
                    ValidateLifetime = true, // validate the expiration
                    ClockSkew = TimeSpan.Zero, // tolerance for the expiration date
                },
                out _
            );
        }
        catch (Exception ex)
        {
            _logger.LogException($"Failed to validate refreshTokenValue: `{refreshTokenValue}`.", ex);
        }

        return decodedRefreshTokenPrincipal?.Claims
            ?.FirstOrDefault(c => string.Equals(c.Type, ClaimTypes.SerialNumber, StringComparison.Ordinal))
            ?.Value;
    }

    private (string RefreshTokenValue, string RefreshTokenSerial) CreateRefreshToken()
    {
        var refreshTokenSerial = CryptographicHelper.CreateCryptographicallySecureGuid()
            .ToString().Replace("-", "", StringComparison.Ordinal);

        var claims = new List<Claim>
        {
            // Unique Id for all Jwt tokes
            new(JwtRegisteredClaimNames.Jti,
                CryptographicHelper.CreateCryptographicallySecureGuid().ToString(),
                ClaimValueTypes.String),
            // Issued at
            new(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64),
            // for invalidation
            new(ClaimTypes.SerialNumber, refreshTokenSerial, ClaimValueTypes.String)
        };

        var keyBytes = Encoding.ASCII.GetBytes(_config.Secret);
        var key = new SymmetricSecurityKey(keyBytes);

        var now = DateTime.UtcNow;

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            Expires = now.AddMinutes(_config.RefreshTokenExpirationMinutes),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        var tokenString = tokenHandler.WriteToken(token);

        return (tokenString, refreshTokenSerial);
    }


    private Task<(string AccessToken, IEnumerable<Claim> Claims)> CreateAccessTokenAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var claims = new ClaimsIdentity([
            // Unique Id for all Jwt tokes
            new Claim(JwtRegisteredClaimNames.Jti,
                CryptographicHelper.CreateCryptographicallySecureGuid().ToString(), ClaimValueTypes.String),
            // Issued at
            new Claim(JwtRegisteredClaimNames.Iat,
                      DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                      ClaimValueTypes.Integer64),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Name, user.UserName ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.GivenName, user.DisplayName),
            new Claim(JwtRegisteredClaimNames.GivenName, user.DisplayName),
            new Claim(ClaimTypes.SerialNumber, user.SerialNumber ?? "", ClaimValueTypes.String),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture),ClaimValueTypes.String),
            new Claim("active",$"{user.IsActive}",ClaimValueTypes.Boolean)
        ]);

        var roles = _roleManager.FindUserRoles(user.Id);

        foreach (var role in roles)
        {
            claims.AddClaim(new Claim(ClaimTypes.Role, role.Name ?? string.Empty, ClaimValueTypes.String));
        }

        var keyBytes = Encoding.ASCII.GetBytes(_config.Secret);
        var key = new SymmetricSecurityKey(keyBytes);

        var now = DateTime.UtcNow;

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = claims,
            NotBefore = now,
            Expires = now.AddMinutes(_config.AccessTokenExpirationMinutes),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        var tokenString = tokenHandler.WriteToken(token);

        return Task.FromResult((tokenString, claims.Claims));
    }

    public string GenerateOtpCode(int length = 6)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
        }
        var otpCode = "".AppendRandomCode(length);
        return otpCode.ToString();
    }
}