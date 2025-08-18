using System.ComponentModel;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public enum BookingStatus
{
    [Description("تایید")]
    Confirmed = 0,
    [Description("انجام")]
    Completed = 1,
    [Description("لغو")]
    Cancelled = 2
}
