using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class MeetingRoom : BaseEntity<int>
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; }
    public TimeSpan DailyStartTime { get; set; }
    public TimeSpan DailyEndTime { get; set; }
    public int MaxBookingDurationMinutes { get; set; }
    public decimal BasePricePerHour { get; set; }

    public virtual ICollection<RoomImage> Images { get; set; } = [];

    public virtual ICollection<RoomAttrValue> Attributes { get; set; } = [];
}