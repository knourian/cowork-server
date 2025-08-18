namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record CancelMeetingRoomBookingRequest
{
    public int RoomId { get; set; }
    public long BookingId { get; set; }
}
