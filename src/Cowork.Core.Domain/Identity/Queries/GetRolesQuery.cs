using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetRolesQuery : IQuery<Response<IList<RoleAndUsersCountDto>>>
{
}
