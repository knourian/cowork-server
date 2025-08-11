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

    [HttpGet("{roomId}")]
    public async Task<Response<List<RoomBookingDto>>> GetMeetingRoomByIdAsync([FromRoute] int roomId,
                                                                [FromQuery] DateOnly startDate,
                                                                [FromQuery] DateOnly endDate,
                                                                CancellationToken cancellationToken)
    {
        if (startDate == default || endDate == default)
        {
            return Response<List<RoomBookingDto>>.Error(ErrorCode.BadRequest, message: "Start date and end date must be provided.");
        }
        if (startDate >= endDate)
        {
            return Response<List<RoomBookingDto>>.Error(ErrorCode.BadRequest, message: "Start date must be before end date.");
        }


        var query = new GetMeetingRoomsBookingQuery { RoomId = roomId, StartDate = startDate, EndDate = endDate };
        var result = await Mediator.Send(query, cancellationToken);
        return result;
    }
}
