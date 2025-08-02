using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Application.Identity.Commands;
public class CreateUserCommandHandler : CommandHandler<CreateUserCommand, Response<bool>>
{
    private readonly IApplicationUserManager _userManager;
    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager) : base(unitOfWork)
    {
        _userManager = userManager;
    }

    public override async Task<Response<bool>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserName = request.UserName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            IsActive = request.IsActive
        };

        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (!identityResult.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, identityResult.Errors.ToErrorModelList());
        }

        var result = await _userManager.AddOrUpdateUserRolesAsync(user.Id, request.RoleIds);

        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);
    }
}
