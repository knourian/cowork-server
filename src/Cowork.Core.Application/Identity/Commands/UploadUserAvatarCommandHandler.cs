using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Framework.ObjectStorage.Contracts;
using CoWork.Framework.ObjectStorage.Models;

namespace CoWork.Core.Application.Identity.Commands;
public class UploadUserAvatarCommandHandler : CommandHandler<UploadUserAvatarCommand, BoolResponse>
{
    private readonly IApplicationUserManager _userManager;
    private readonly IFileStorage _fileStorage;
    public UploadUserAvatarCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager, IFileStorage fileStorage) : base(unitOfWork)
    {
        _userManager = userManager;
        _fileStorage = fileStorage;
    }

    public override async Task<BoolResponse> Handle(UploadUserAvatarCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindUserByIdAsync(request.UserId);
        if (user is null)
        {
            return BoolResponse.Error(ErrorCode.NotFound, message: "User Not Found");
        }

        if (request.Avatar == null)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "Avatar File is empty");
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        var fileExtension = Path.GetExtension(request.Avatar.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "Unsupported image file extension");
        }


        var fileStream = request.Avatar.OpenReadStream();
        var fileName = $"{Guid.NewGuid()}_{request.Avatar.FileName}";
        var fileUploadRequest = new FileUploadRequest
        {
            FileName = fileName,
            FileStream = fileStream,
            ContentType = MimeTypes.MimeTypeMap.GetMimeType(fileName),
            Path = Path.Combine("avatars", fileName),
        };
        var fileUrl = await _fileStorage.UploadFileAsync(fileUploadRequest);
        user.AvatarUrl = fileUrl.Src;
        var result = await _userManager.UpdateUserAndSecurityStampAsync(request.UserId, u => u.AvatarUrl = fileUrl.Src);


        if (!result.Succeeded)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return BoolResponse.Success(true);

    }
}
