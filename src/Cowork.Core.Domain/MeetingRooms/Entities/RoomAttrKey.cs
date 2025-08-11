using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class RoomAttrKey : BaseEntity<int>
{
    public string Key { get; set; } = "";
    public string Description { get; set; } = "";
}
