using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Commands;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.Extensions.Logging;

namespace CoWork.Core.Application.MeetingRooms.Commands;
public class CancelMeetingRoomBookingCommandHandler : CommandHandler<CancelMeetingRoomBookingCommand, BoolResponse>
{
    private readonly IRoomBookingCommandRepository _roomBookingRepository;
    private readonly ILogger<CancelMeetingRoomBookingCommandHandler> _logger;

    public CancelMeetingRoomBookingCommandHandler(IUnitOfWork unitOfWork,
                                                  IRoomBookingCommandRepository roomBookingRepository,
                                                  ILogger<CancelMeetingRoomBookingCommandHandler> logger) : base(unitOfWork)
    {
        _roomBookingRepository = roomBookingRepository;
        _logger = logger;
    }

    public override async Task<BoolResponse> Handle(CancelMeetingRoomBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _roomBookingRepository.GetByIdAsync(request.BookingId);

        if (booking == null)
        {
            _logger.LogError("Booking with ID {BookingId} not found.", request.BookingId);
            return BoolResponse.Error(ErrorCode.NotFound, message: "Booking not found.");
        }

        if (booking.UserId != request.UserId)
        {
            _logger.LogError("User {UserId} is not authorized to cancel booking {BookingId}.", request.UserId, request.BookingId);
            return BoolResponse.Error(ErrorCode.UnAuthorized, message: "You are not authorized to cancel this booking.");
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            _logger.LogWarning("Booking {BookingId} is already cancelled.", request.BookingId);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Booking is already cancelled.");
        }

        if (booking.GeorgianDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
        {
            _logger.LogWarning("Cannot cancel booking {BookingId} for past date {Date}.", request.BookingId, booking.GeorgianDate);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Cannot cancel booking for a past date.");
        }

        if (booking.GeorgianDate == DateOnly.FromDateTime(DateTime.UtcNow.Date))
        {
            var bookingStartDateTime = DateTime.UtcNow.Date.Add(booking.StartTime);
            if (bookingStartDateTime <= DateTime.UtcNow && bookingStartDateTime > DateTime.UtcNow.AddHours(-1))
            {
                _logger.LogWarning("Cannot cancel booking {BookingId} within one hour of start time {StartTime}.", request.BookingId, booking.StartTime);
                return BoolResponse.Error(ErrorCode.ValidationError, message: "Cannot cancel booking within one hour of start time.");
            }
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;

        await _roomBookingRepository.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BoolResponse.Success(true, message: "Booking cancelled successfully.");
    }
}
