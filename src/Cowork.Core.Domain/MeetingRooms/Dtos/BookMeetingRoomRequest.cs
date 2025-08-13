namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record BookMeetingRoomRequest
{
    public int RoomId { get; set; }
    public DateOnly Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }


}
