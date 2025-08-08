using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;

using Microsoft.Extensions.Logging;

namespace CoWork.Core.Application.Identity.Commands;
public class OtpConfirmCommandHandler : CommandHandler<OtpConfirmCommand, BoolResponse>
{
    private readonly IUserOtpCodeCommandRepository _otpCodeCommandRepository;
    private readonly ILogger<OtpConfirmCommandHandler> _logger;
    public OtpConfirmCommandHandler(IUnitOfWork unitOfWork,
                                    IUserOtpCodeCommandRepository otpCodeCommandRepository,
                                    ILogger<OtpConfirmCommandHandler> logger) : base(unitOfWork)
    {
        _otpCodeCommandRepository = otpCodeCommandRepository;
        _logger = logger;
    }

    public override async Task<BoolResponse> Handle(OtpConfirmCommand request, CancellationToken cancellationToken)
    {
        var otpCode = await _otpCodeCommandRepository.GetByRecipient(request.Mobile, request.Email);

        if (otpCode == null)
        {
            _logger.LogWarning("OTP code not found for recipient: {Recipient}", request.Mobile ?? request.Email);
            return BoolResponse.Error(ErrorCode.NotFound, message: "Requested User Info Not Found");
        }

        if (otpCode.IsExpired)
        {
            _logger.LogWarning("OTP code expired for recipient: {Recipient}", request.Mobile ?? request.Email);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "OTP Code Expired");
        }

        if (!string.Equals(otpCode.Code, request.OtpCode, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid OTP code for recipient: {Recipient}", request.Mobile ?? request.Email);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Invalid OTP Code");
        }

        otpCode.Confirmed();

        await _otpCodeCommandRepository.UpdateAsync(otpCode);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BoolResponse.Success(message: "OTP Code Confirmed Successfully");
    }
}
