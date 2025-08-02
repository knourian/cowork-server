using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.Identity.Contracts;

public interface ITokenStore
{
    Task AddUserTokenAsync(UserToken userToken);
    Task AddUserTokenAsync(User user, string refreshTokenSerial, string accessToken, string refreshTokenSourceSerial);
    Task<bool> IsValidTokenAsync(string accessToken, long userId);
    Task DeleteExpiredTokensAsync();
    Task<UserToken> FindTokenAsync(string refreshTokenValue);
    Task DeleteTokenAsync(string refreshTokenValue);
    Task DeleteTokensWithSameRefreshTokenSourceAsync(string refreshTokenIdHashSource);
    Task InvalidateUserTokensAsync(long userId);
    Task RevokeUserBearerTokensAsync(string userIdValue, string refreshTokenValue = null);
}