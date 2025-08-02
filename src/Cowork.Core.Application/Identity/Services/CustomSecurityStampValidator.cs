using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Application.Identity.Services;

public class CustomSecurityStampValidator : SecurityStampValidator<User>
{
    public CustomSecurityStampValidator(
        IOptions<SecurityStampValidatorOptions> options,
        IApplicationSignInManager signInManager,
        ILoggerFactory logger)
        : base(options, (SignInManager<User>)signInManager, logger)
    {
    }
}