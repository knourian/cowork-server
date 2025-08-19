using System.ComponentModel;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public enum BookingStatus
{
    [Description("موفق")]
    Confirmed = 0,
    [Description("رزرو")]
    Pending = 1,
    [Description("لغو")]
    Cancelled = 2
}
