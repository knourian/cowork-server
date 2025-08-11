using CoWork.Core.Domain.Base.Entities;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class RoomBooking : BaseEntity<long>
{
    public int RoomId { get; set; }
    public long UserId { get; set; }
    public string PersianDate { get; set; } = ""; // e.g., "1404-05-22"
    public DateOnly GeorgianDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public decimal BasePricePerHourAtBooking { get; set; }
    public int ReservedAllowanceMinutes { get; set; }
    public int BillableMinutes { get; set; }
    public decimal TotalAmountRial { get; set; }
    public virtual MeetingRoom Room { get; set; } = null!;
    public virtual User OwnerUser { get; set; } = null!;
}
