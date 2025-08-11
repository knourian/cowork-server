using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.MeetingRooms.Entities;

public class UserMonthlyAllowance
{
    public long UserId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public int UsedMinutes { get; set; }
    public int RemainingMinutes { get; set; }
    public virtual User User { get; set; } = null!;
}
