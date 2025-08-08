using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.ObjectStorage.Contracts;
using CoWork.Framework.ObjectStorage.Models;

namespace CoWork.Core.Application.Identity.Commands;
public class RegisterUserCommandHandler : CommandHandler<RegisterUserCommand, BoolResponse>
{
    private readonly IApplicationUserManager _userManager;
    private readonly IFileStorage _fileStorage;
    private readonly IApplicationRoleManager _roleManager;
    private readonly IUserOtpCodeCommandRepository _otpCodeRepository;
    public RegisterUserCommandHandler(IUnitOfWork unitOfWork,
                                      IApplicationUserManager userManager,
                                      IFileStorage fileStorage,
                                      IApplicationRoleManager roleManager,
                                      IUserOtpCodeCommandRepository otpCodeRepository) : base(unitOfWork)
    {
        _userManager = userManager;
        _fileStorage = fileStorage;
        _roleManager = roleManager;
        _otpCodeRepository = otpCodeRepository;
    }

    public override async Task<BoolResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var otpCode = await _otpCodeRepository.GetByRecipient(request.Mobile, request.Email);

        if (otpCode == null || !otpCode.IsConfirmed)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "Otp Code is not confirmed");
        }

        var user = new User
        {
            FirstName = request.Name,
            LastName = request.LastName,
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.Mobile,
            DateOfBirth = request.DateOfBirth,
            NationalCode = request.NationalCode,
            IsActive = false,
        };

        if (request.File != null)
        {

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var fileExtension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BoolResponse.Error(ErrorCode.BadRequest, message: "Unsupported image file extension");
            }

            var fileStream = request.File.OpenReadStream();
            var fileName = $"{Guid.NewGuid()}_{request.File.FileName}";
            var fileUploadRequest = new FileUploadRequest
            {
                FileName = fileName,
                FileStream = fileStream,
                ContentType = MimeTypes.MimeTypeMap.GetMimeType(fileName),
                Path = Path.Combine("avatars", fileName),
            };
            var fileUrl = await _fileStorage.UploadFileAsync(fileUploadRequest);
            user.NationalCardUrl = fileUrl.Src;
        }

        await _roleManager.EnsureRoleExists(ConstantRoles.User);

        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (!identityResult.Succeeded)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, identityResult.Errors.ToErrorModelList());
        }

        var result = await _userManager.AddToRoleAsync(user, ConstantRoles.User);

        if (!result.Succeeded)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BoolResponse.Success(true);
    }
}
