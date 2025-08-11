namespace CoWork.Core.Domain.MeetingRooms.Entities;
public class RoomImage
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string Url { get; set; } = "";
    public int Order { get; set; }
    public MeetingRoom Room { get; set; } = null!;
}
