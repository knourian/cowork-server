using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Commands;
public record CancelMeetingRoomBookingCommand : ICommand<BoolResponse>
{
    public int RoomId { get; set; }
    public long BookingId { get; set; }
    public long UserId { get; set; }
}