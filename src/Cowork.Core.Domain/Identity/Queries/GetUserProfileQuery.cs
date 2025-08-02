using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Framework.Contracts;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetUserProfileQuery : IQuery<Response<UserProfileDto>>
{
    public string UserId { get; set; }
    public IUserInfo User { get; set; }
}
