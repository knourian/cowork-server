using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetRolesDetailQuery : IQuery<Response<RoleDetailResponseDto>>
{
    public GetRolesDetailQuery(long roleId)
    {
        RoleId = roleId;
    }

    public long RoleId { get; }
}
