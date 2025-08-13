
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Commands;
public record BookMeetingRoomCommand : ICommand<BoolResponse>
{
    public int RoomId { get; set; }
    public long UserId { get; set; }
    public DateOnly Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
