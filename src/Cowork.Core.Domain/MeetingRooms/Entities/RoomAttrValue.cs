using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class RoomAttrValue : BaseEntity<int>
{
    public int RoomId { get; set; }
    public int AttrKeyId { get; set; }
    public string Value { get; set; } = "";
    public virtual MeetingRoom Room { get; set; } = null!;
    public virtual RoomAttrKey AttrKey { get; set; } = null!;
}
