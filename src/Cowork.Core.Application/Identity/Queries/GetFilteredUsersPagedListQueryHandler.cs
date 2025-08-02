using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Requests;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetFilteredUsersPagedListQueryHandler : QueryHandler<GetFilteredUsersPagedListQuery, Response<UserRoleListDto>>
{
    private readonly IApplicationUserManager _userManager;

    public GetFilteredUsersPagedListQueryHandler(IApplicationUserManager userManager)
    {
        _userManager = userManager;
    }

    public override async Task<Response<UserRoleListDto>> Handle(GetFilteredUsersPagedListQuery request, CancellationToken cancellationToken)
    {
        var model = new SearchUsersRequestDto
        {
            HasEmailConfirmed = request.HasEmailConfirmed,
            IsPartOfEmail = request.IsPartOfEmail,
            IsPartOfLastName = request.IsPartOfLastName,
            IsPartOfName = request.IsPartOfName,
            IsPartOfUserName = request.IsPartOfUserName,
            IsUserId = request.IsUserId,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            ShowAllUsers = request.ShowAllUsers,
            TextToFind = request.TextToFind,
            UserIsActive = request.UserIsActive,
            UserIsLockedOut = request.UserIsLockedOut
        };


        var result = await _userManager.GetPagedUsersListAsync(model);


        return Response<UserRoleListDto>.Success(result);
    }
}
