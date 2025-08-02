using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.Contracts;
using CoWork.Framework.Helpers;

namespace CoWork.Infrastructure.Persistence.Identity.Users;

public class TokenStore : ITokenStore
{
    private readonly DbSet<UserToken> _tokens;
    private readonly JwtConfig _config;
    private readonly ITokenFactoryService _tokenFactoryService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICachedService _cache;

    public TokenStore(IUnitOfWork unitOfWork,
                      IOptionsMonitor<SiteSetting> siteSettings,
                      ITokenFactoryService tokenFactoryService,
                      ICachedService cache)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(siteSettings);

        _tokenFactoryService = tokenFactoryService;
        _unitOfWork = unitOfWork;
        _tokens = unitOfWork.GetDbSet<UserToken>();
        _config = siteSettings.CurrentValue.JwtConfig;
        _cache = cache;
    }

    public async Task AddUserTokenAsync(UserToken userToken)
    {
        ArgumentNullException.ThrowIfNull(userToken);

        if (!_config.AllowMultipleLoginsFromTheSameUser)
        {
            await InvalidateUserTokensAsync(userToken.UserId);
        }

        await DeleteTokensWithSameRefreshTokenSourceAsync(userToken.RefreshTokenIdHashSource);
        _tokens.Add(userToken);

        await _unitOfWork.SaveChangesAsync();
    }

    public Task AddUserTokenAsync(User user, string refreshTokenSerial, string accessToken, string refreshTokenSourceSerial)
    {
        ArgumentNullException.ThrowIfNull(user);

        var now = DateTimeOffset.UtcNow;
        var token = new UserToken
        {
            UserId = user.Id,
            RefreshTokenIdHash = CryptographicHelper.GetSHA256Hash(refreshTokenSerial),
            RefreshTokenIdHashSource = string.IsNullOrWhiteSpace(refreshTokenSourceSerial)
                ? null
                : CryptographicHelper.GetSHA256Hash(refreshTokenSourceSerial),
            AccessTokenHash = CryptographicHelper.GetSHA256Hash(accessToken),
            RefreshTokenExpiresDateTime =
                now.AddMinutes(_config.RefreshTokenExpirationMinutes),
            AccessTokenExpiresDateTime = now.AddMinutes(_config.AccessTokenExpirationMinutes),
            Name = "CoWork",
            LoginProvider = "CoWork"
        };

        return AddUserTokenAsync(token);
    }

    public async Task<bool> IsValidTokenAsync(string accessToken, long userId)
    {
        var cacheKey = $"TokenExpiresAt:{accessToken}:{userId}";
        var cachedExpiresAt = await _cache.GetAsync<DateTimeOffset?>(cacheKey, CancellationToken.None);

        if (cachedExpiresAt.HasValue)
        {
            return cachedExpiresAt.Value >= DateTimeOffset.UtcNow;
        }
        var accessTokenHash = CryptographicHelper.GetSHA256Hash(accessToken);
        var expiresAt = await _tokens.AsNoTracking()
            .Where(x => x.AccessTokenHash == accessTokenHash && x.UserId == userId)
            .Select(x => x.AccessTokenExpiresDateTime)
            .FirstOrDefaultAsync();
        if (expiresAt == default)
        {
            return false;
        }
        await _cache.SetAsync(cacheKey, expiresAt, expiresAt - DateTimeOffset.UtcNow, CancellationToken.None);

        return expiresAt >= DateTimeOffset.UtcNow;
    }

    public async Task DeleteExpiredTokensAsync()
    {
        var now = DateTimeOffset.UtcNow;
        await _tokens.Where(x => x.RefreshTokenExpiresDateTime < now)
            .ForEachAsync(userToken => _tokens.Remove(userToken));

        await _unitOfWork.SaveChangesAsync();
    }

    public Task<UserToken> FindTokenAsync(string refreshTokenValue)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenValue))
        {
            return Task.FromResult<UserToken>(null);
        }

        var refreshTokenSerial = _tokenFactoryService.GetRefreshTokenSerial(refreshTokenValue);
        if (string.IsNullOrWhiteSpace(refreshTokenSerial))
        {
            return Task.FromResult<UserToken>(null);
        }

        var refreshTokenIdHash = CryptographicHelper.GetSHA256Hash(refreshTokenSerial);
        var userToken = _tokens.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.RefreshTokenIdHash == refreshTokenIdHash);

        return userToken;
    }

    public async Task DeleteTokenAsync(string refreshTokenValue)
    {
        var token = await FindTokenAsync(refreshTokenValue);
        if (token != null)
        {
            _tokens.Remove(token);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteTokensWithSameRefreshTokenSourceAsync(string refreshTokenIdHashSource)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenIdHashSource))
        {
            return;
        }

        await _tokens.Where(t => t.RefreshTokenIdHashSource == refreshTokenIdHashSource ||
                                 (t.RefreshTokenIdHash == refreshTokenIdHashSource &&
                                  t.RefreshTokenIdHashSource == null))
            .ForEachAsync(userToken => _tokens.Remove(userToken));
    }

    public async Task InvalidateUserTokensAsync(long userId)
    {
        var tokens = await _tokens.Where(x => x.UserId == userId).ToListAsync();

        foreach (var token in tokens)
        {
            var cacheKey = $"TokenExpiresAt:{token.AccessTokenHash}:{userId}";
            await _cache.RemoveAsync(cacheKey, CancellationToken.None);
        }

        _tokens.RemoveRange(tokens);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RevokeUserBearerTokensAsync(string userIdValue, string refreshTokenValue = null)
    {
        if (!string.IsNullOrWhiteSpace(userIdValue) &&
            long.TryParse(userIdValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var userId) &&
            _config.AllowSignOutAllUserActiveClients)
        {
            await InvalidateUserTokensAsync(userId);
        }

        if (!string.IsNullOrWhiteSpace(refreshTokenValue))
        {
            var refreshTokenSerial = _tokenFactoryService.GetRefreshTokenSerial(refreshTokenValue);
            if (!string.IsNullOrWhiteSpace(refreshTokenSerial))
            {
                var refreshTokenIdHashSource = CryptographicHelper.GetSHA256Hash(refreshTokenSerial);
                await DeleteTokensWithSameRefreshTokenSourceAsync(refreshTokenIdHashSource);
            }
        }

        await DeleteExpiredTokensAsync();
    }
}