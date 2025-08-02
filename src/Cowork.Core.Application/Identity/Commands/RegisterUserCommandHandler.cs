using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Application.Identity.Commands;
public class RegisterUserCommandHandler : CommandHandler<RegisterUserCommand, BoolResponse>
{
    private readonly IApplicationUserManager _userManager;
    public RegisterUserCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager) : base(unitOfWork)
    {
        _userManager = userManager;
    }

    public override async Task<BoolResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            FirstName = request.Name,
            LastName = request.LastName,
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.Mobile,
            DateOfBirth = request.DateOfBirth,
            NationalCode = request.NationalCode,
            IsActive = false,
        };

        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (!identityResult.Succeeded)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, identityResult.Errors.ToErrorModelList());
        }

        var result = await _userManager.AddToRoleAsync(user, "user");

        if (!result.Succeeded)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BoolResponse.Success(true);
    }
}
