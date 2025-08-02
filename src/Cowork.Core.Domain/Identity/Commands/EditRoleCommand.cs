using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record EditRoleCommand : ICommand<Response<bool>>
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string[] ActionIds { set; get; }
}
