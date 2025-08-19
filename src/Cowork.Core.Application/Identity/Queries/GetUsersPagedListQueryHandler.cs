using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetUsersPagedListQueryHandler : QueryHandler<GetUsersPagedListQuery, Response<UserRoleListDto>>
{
    private readonly IApplicationUserManager _userManager;

    public GetUsersPagedListQueryHandler(IApplicationUserManager userManager)
    {
        _userManager = userManager;
    }

    public override async Task<Response<UserRoleListDto>> Handle(GetUsersPagedListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(nameof(request));

        var result = await _userManager.GetPagedUsersListAsync(
            request.PageNumber - 1,
            request.PageSize,
            request.SortField,
            request.SortOrder,
            request.Search,
            true);

        return Response<UserRoleListDto>.Success(result);
    }
}
