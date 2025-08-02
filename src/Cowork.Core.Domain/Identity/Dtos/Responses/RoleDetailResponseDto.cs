namespace CoWork.Core.Domain.Identity.Dtos.Responses;
public record RoleDetailResponseDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string[] ActionIds { get; set; }
}
