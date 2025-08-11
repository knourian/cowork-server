namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record RoomBookingDto
{
    public long Id { get; set; }
    public DateOnly BookingDate { get; set; }
    public string PersianDate { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public long UserId { get; set; }
    public string UserName { get; set; }
    public string AvatarUrl { get; set; }

}
