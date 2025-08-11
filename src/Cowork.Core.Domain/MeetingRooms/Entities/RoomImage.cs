using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class RoomImage : BaseEntity<int>
{
    public int RoomId { get; set; }
    public string Url { get; set; } = "";
    public int Order { get; set; }
    public MeetingRoom Room { get; set; } = null!;
}
