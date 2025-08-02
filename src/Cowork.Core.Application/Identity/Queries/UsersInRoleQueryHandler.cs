using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class UsersInRoleQueryHandler : QueryHandler<UsersInRoleQuery, Response<List<UserDto>>>
{
    private readonly IApplicationRoleManager _roleManager;

    public UsersInRoleQueryHandler(IApplicationRoleManager roleManager)
    {
        _roleManager = roleManager;
    }

    public override async Task<Response<List<UserDto>>> Handle(UsersInRoleQuery request, CancellationToken cancellationToken)
    {
        var queryResult = await _roleManager.GetPagedApplicationUsersInRoleListAsync(request.RoleId,
                                                                                     request.PageNumber - 1,
                                                                                     request.PageSize,
                                                                                     request.SortField,
                                                                                     request.SortOrder,
                                                                                     true);

        var result = Response<List<UserDto>>.Success(queryResult.Users);


        return result;
    }
}
