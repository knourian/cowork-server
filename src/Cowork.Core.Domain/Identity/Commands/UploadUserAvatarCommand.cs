using CoWork.Framework.MediatR.Contracts;

using Microsoft.AspNetCore.Http;

namespace CoWork.Core.Domain.Identity.Commands;
public record UploadUserAvatarCommand : ICommand<BoolResponse>
{
    public long? UserId { get; set; }
    public IFormFile Avatar { get; set; }
}
