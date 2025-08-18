using CoWork.Core.Domain.MeetingRooms.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record UserRoomBookingDto
{
    public long Id { get; set; }
    public string RoomName { get; set; }
    public DateOnly BookingDate { get; set; }
    public string PersianDate { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public BookingStatus BookingStatus { get; set; }
    public string BookingStatusTitle => BookingStatus.GetDescription();
}
