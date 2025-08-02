using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetUserDetailQuery : IQuery<Response<UserDto>>
{
    public long UserId { get; set; }
}
