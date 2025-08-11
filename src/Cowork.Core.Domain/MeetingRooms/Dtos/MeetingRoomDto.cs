namespace CoWork.Core.Domain.MeetingRooms.Dtos;
public record MeetingRoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public List<string> Attributes { get; set; } = new List<string>();
    public List<string> Images { get; set; } = new List<string>();
}
