using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Framework.AspNetCore.Requests;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record UsersInRoleQuery : IQuery<Response<List<UserDto>>>
{
    public UsersInRoleQuery(long roleId, int pageNumber, int pageSize, string sortField, SortOrder sortOrder)
    {
        RoleId = roleId;
        PageNumber = pageNumber;
        PageSize = pageSize;
        SortField = sortField;
        SortOrder = sortOrder;
    }

    public long RoleId { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public string SortField { get; }
    public SortOrder SortOrder { get; }
}
