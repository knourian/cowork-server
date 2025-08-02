using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetUserProfileQueryHandler : QueryHandler<GetUserProfileQuery, Response<UserProfileDto>>
{
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
    public override async Task<Response<UserProfileDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
    {
        var result = new UserProfileDto
        {
            UserId = request.UserId,
            UserName = request.User.CurrentUser.FindFirst("name")?.Value,
            Email = request.User.CurrentUser.FindFirst("email")?.Value,
            FirstName = request.User.CurrentUser.Identity.GetUserFirstName(),
            LastName = request.User.CurrentUser.Identity.GetUserLastName(),
            //Roles = request.User.CurrentUser.()
        };

        return Response<UserProfileDto>.Success(result);
    }
}
