using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.Identity.Contracts;

public interface ITokenFactoryService
{
    Task<JwtTokensData> CreateJwtTokensAsync(User user);
    string GetRefreshTokenSerial(string refreshTokenValue);
    string GenerateOtpCode(int length = 6);
}