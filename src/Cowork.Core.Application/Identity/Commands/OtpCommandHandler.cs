using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.Notifications.Models;

using Microsoft.Extensions.Logging;

namespace CoWork.Core.Application.Identity.Commands;
public class OtpCommandHandler : CommandHandler<OtpCommand, Response<OtpResponse>>
{
    private readonly IUserOtpCodeCommandRepository _otpCodeCommandRepository;
    private readonly ILogger<OtpCommandHandler> _logger;
    private readonly ITokenFactoryService _tokenFactoryService;
    private readonly INotificationService _notificationService;
    public OtpCommandHandler(IUnitOfWork unitOfWork, IUserOtpCodeCommandRepository otpCodeCommandRepository, ILogger<OtpCommandHandler> logger, ITokenFactoryService tokenFactoryService, INotificationService notificationService) : base(unitOfWork)
    {
        _otpCodeCommandRepository = otpCodeCommandRepository;
        _logger = logger;
        _tokenFactoryService = tokenFactoryService;
        _notificationService = notificationService;
    }

    public override async Task<Response<OtpResponse>> Handle(OtpCommand request, CancellationToken cancellationToken)
    {

        var code = _tokenFactoryService.GenerateOtpCode();
        _logger.LogInformation("Generated OTP code: {Code}", code);
        if (!request.Mobile.IsNullOrEmpty())
        {
            var notification = new SmsNotificationModel(request.Mobile, NotificationPriority.Normal, code);
            await _notificationService.SendNotificationAsync(notification);
        }
        else if (!request.Email.IsNullOrEmpty())
        {
            var notification = new EmailNotificationModel(request.Email, NotificationPriority.Normal, "DigiNext OTP Code", code, "");
            await _notificationService.SendNotificationAsync(notification);
        }
        else
        {
            return Response<OtpResponse>.Error(ErrorCode.ValidationError, message: "Mobile or Email must be provided.");
        }

        var recipient = request.Mobile.IsNullOrEmpty() ? request.Email : request.Mobile;
        var userOtpCode = new UserOtpCode(recipient, code);

        await _otpCodeCommandRepository.AddAsync(userOtpCode, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new OtpResponse
        {
            ValidUntil = userOtpCode.ValidUntil,
        };

        return Response<OtpResponse>.Success(response, message: "OTP has been sent successfully.");
    }
}
