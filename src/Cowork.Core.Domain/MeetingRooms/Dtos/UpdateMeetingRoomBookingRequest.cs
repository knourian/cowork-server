namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record UpdateMeetingRoomBookingRequest
{
    public int RoomId { get; set; }
    public long BookingId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
