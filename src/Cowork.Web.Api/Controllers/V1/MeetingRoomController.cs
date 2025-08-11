using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Queries;
using CoWork.Framework.Web;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoWork.Web.Api.Controllers.V1;

[ApiController]
[AllowAnonymous]
[Route("api/v1/meeting-room")]
public class MeetingRoomController : BaseController
{
    [HttpGet("")]
    public async Task<Response<List<MeetingRoomDto>>> GetMeetingRoomsAsync(CancellationToken cancellationToken)
    {
        var query = new GetMeetingRoomsQuery();
        var result = await Mediator.Send(query, cancellationToken);
        return result;
    }
}
