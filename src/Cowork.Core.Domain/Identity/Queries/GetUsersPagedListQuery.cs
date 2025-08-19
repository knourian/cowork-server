using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.AspNetCore.Requests;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetUsersPagedListQuery : IQuery<Response<UserRoleListDto>>
{
    public GetUsersPagedListQuery(int pageNumber, int pageSize, string field, SortOrder sortOrder, string search)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        SortField = field;
        SortOrder = sortOrder;
        Search = search;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
    public string SortField { get; }
    public SortOrder SortOrder { get; }
    public string Search { get; set; }

}