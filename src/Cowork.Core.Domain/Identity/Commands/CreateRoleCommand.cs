using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record CreateRoleCommand : ICommand<Response<bool>>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string[] ActionIds { set; get; }
}
