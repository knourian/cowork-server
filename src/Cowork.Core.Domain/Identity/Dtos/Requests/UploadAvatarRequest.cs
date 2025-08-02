using Microsoft.AspNetCore.Http;

namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public class UploadAvatarRequest
{
    public IFormFile Avatar { get; set; }
}
