using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetUserDetailQueryHandler : QueryHandler<GetUserDetailQuery, Response<UserDto>>
{
    private readonly IApplicationUserManager _userManager;

    public GetUserDetailQueryHandler(IApplicationUserManager userManager)
    {
        _userManager = userManager;
    }

    public override async Task<Response<UserDto>> Handle(GetUserDetailQuery request, CancellationToken cancellationToken)
    {
        var result = await _userManager.GetUserByIdAsync(request.UserId);

        if (result == null)
        {
            return Response<UserDto>.Error(ErrorCode.NotFound);
        }

        return Response<UserDto>.Success(result);
    }
}
