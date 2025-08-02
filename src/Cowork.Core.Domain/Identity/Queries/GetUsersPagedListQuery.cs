using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.AspNetCore.Requests;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetUsersPagedListQuery : IQuery<Response<UserRoleListDto>>
{
    public GetUsersPagedListQuery(int pageNumber, int pageSize, string field, SortOrder sortOrder)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        Field = field;
        SortOrder = sortOrder;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
    public string Field { get; }
    public SortOrder SortOrder { get; }
}