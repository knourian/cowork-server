using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Commands;
public record UpdateMeetingRoomBookingCommand : ICommand<BoolResponse>
{
    public int RoomId { get; set; }
    public long BookingId { get; set; }
    public long UserId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}