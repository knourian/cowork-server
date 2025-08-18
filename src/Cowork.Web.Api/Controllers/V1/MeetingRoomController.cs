using CoWork.Core.Domain.MeetingRooms.Commands;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Queries;
using CoWork.Core.Domain.MeetingRooms.Validators;
using CoWork.Framework.Web;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoWork.Web.Api.Controllers.V1;

[ApiController]
[Authorize]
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

    [HttpPost("book")]
    public async Task<BoolResponse> BookMeetingRoomAsync([FromBody] BookMeetingRoomRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!UserInfo.IsActive)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "User Is not Active");
        }

        var validator = new BookMeetingRoomValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return BoolResponse.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }

        var command = new BookMeetingRoomCommand
        {
            RoomId = model.RoomId,
            UserId = UserInfo.UserId.Value,
            Date = model.Date,
            StartTime = model.StartTime,
            EndTime = model.EndTime
        };
        var result = await Mediator.Send(command, cancellationToken);
        return result;
    }

    [HttpPost("cancel")]
    public async Task<BoolResponse> CancelMeetingRoomBookingAsync([FromBody] CancelMeetingRoomBookingRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!UserInfo.IsActive)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "User Is not Active");
        }
        var command = new CancelMeetingRoomBookingCommand
        {
            RoomId = model.RoomId,
            BookingId = model.BookingId,
            UserId = UserInfo.UserId.Value
        };
        var result = await Mediator.Send(command, cancellationToken);
        return result;
    }

    [HttpPost("update")]
    public async Task<BoolResponse> UpdateMeetingRoomBookingAsync([FromBody] UpdateMeetingRoomBookingRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var validator = new UpdateBookMeetingRoomValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return BoolResponse.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }

        if (!UserInfo.IsActive)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "User Is not Active");
        }
        var command = new UpdateMeetingRoomBookingCommand
        {
            RoomId = model.RoomId,
            BookingId = model.BookingId,
            UserId = UserInfo.UserId.Value,
            StartTime = model.StartTime,
            EndTime = model.EndTime
        };
        var result = await Mediator.Send(command, cancellationToken);
        return result;
    }


    [HttpGet("bookings")]
    public async Task<Response<List<UserRoomBookingDto>>> GetMeetingRoomBookingsAsync([FromQuery] int size = 10,
                                                                                      [FromQuery] int pageNumber = 1,
                                                                                      CancellationToken cancellationToken = default)
    {
        var query = new GetUserMeetingRoomBookingsQuery
        {
            UserId = UserInfo.UserId.Value,
            Size = size,
            PageNumber = pageNumber
        };
        var result = await Mediator.Send(query, cancellationToken);
        return result;
    }
}
