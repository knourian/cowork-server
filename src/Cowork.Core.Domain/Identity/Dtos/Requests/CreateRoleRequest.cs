namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record CreateRoleRequest
{
    public string Name { get; set; }
    public string Description { get; set; }

    public string[] ActionIds { set; get; }
}
