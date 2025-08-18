using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Queries;
public record GetUserMeetingRoomBookingsQuery : IQuery<Response<List<UserRoomBookingDto>>>
{
    public long UserId { get; init; }
    public int Size { get; set; }
    public int PageNumber { get; set; }
}