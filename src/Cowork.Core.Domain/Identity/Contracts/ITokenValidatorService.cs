using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CoWork.Core.Domain.Identity.Contracts;

public interface ITokenValidatorService
{
    Task ValidateAsync(TokenValidatedContext context);
}