using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetFilteredUsersPagedListQuery : IQuery<Response<UserRoleListDto>>
{
    public string TextToFind { set; get; }
    public bool IsPartOfEmail { set; get; }
    public bool IsUserId { set; get; }
    public bool IsPartOfName { set; get; }
    public bool IsPartOfLastName { set; get; }
    public bool IsPartOfUserName { set; get; }
    public bool HasEmailConfirmed { set; get; }
    public bool UserIsActive { set; get; }
    public bool ShowAllUsers { set; get; } = true;
    public bool UserIsLockedOut { set; get; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
