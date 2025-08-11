using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Queries;
public record GetMeetingRoomsBookingQuery : IQuery<Response<List<RoomBookingDto>>>
{
    public int RoomId { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}