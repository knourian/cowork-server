using Microsoft.AspNetCore.Http;

namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record UploadAvatarRequest
{
    public IFormFile Avatar { get; set; }
}
