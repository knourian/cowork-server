using System.Collections.Concurrent;

using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.MeetingRooms.Commands;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CoWork.Core.Application.MeetingRooms.Commands;
public class UpdateMeetingRoomBookingCommandHandler : CommandHandler<UpdateMeetingRoomBookingCommand, BoolResponse>
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _roomLocks = new();


    private readonly IRoomBookingCommandRepository _roomBookingRepository;
    private readonly ILogger<UpdateMeetingRoomBookingCommandHandler> _logger;
    private readonly MeetingRoomConfig _meetingRoomConfig;

    public UpdateMeetingRoomBookingCommandHandler(IUnitOfWork unitOfWork,
                                                  IRoomBookingCommandRepository roomBookingRepository,
                                                  ILogger<UpdateMeetingRoomBookingCommandHandler> logger,
                                                  IOptionsMonitor<SiteSetting> options) : base(unitOfWork)
    {
        _roomBookingRepository = roomBookingRepository;
        _logger = logger;
        _meetingRoomConfig = options.CurrentValue.MeetingRoomConfig;
    }

    public override async Task<BoolResponse> Handle(UpdateMeetingRoomBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _roomBookingRepository.GetByIdAsync(request.BookingId, b => b.Room);

        if (booking == null)
        {
            _logger.LogError("Booking with ID {BookingId} not found.", request.BookingId);
            return BoolResponse.Error(ErrorCode.NotFound, message: "Booking not found.");
        }

        if (booking.UserId != request.UserId)
        {
            _logger.LogError("User {UserId} is not authorized to Edit booking {BookingId}.", request.UserId, request.BookingId);
            return BoolResponse.Error(ErrorCode.UnAuthorized, message: "You are not authorized to Edit this booking.");
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            _logger.LogWarning("Booking {BookingId} is already cancelled.", request.BookingId);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Booking is already cancelled.");
        }

        if (booking.GeorgianDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
        {
            _logger.LogWarning("Cannot update booking {BookingId} for past date {Date}.", request.BookingId, booking.GeorgianDate);
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Cannot update booking for a past date.");
        }

        if (booking.GeorgianDate == DateOnly.FromDateTime(DateTime.UtcNow.Date))
        {
            var bookingStartDateTime = DateTime.UtcNow.Date.Add(booking.StartTime);
            if (bookingStartDateTime <= DateTime.UtcNow && bookingStartDateTime > DateTime.UtcNow.AddHours(-1))
            {
                _logger.LogWarning("Cannot update booking {BookingId} within one hour of start time {StartTime}.", request.BookingId, booking.StartTime);
                return BoolResponse.Error(ErrorCode.ValidationError, message: "Cannot update booking within one hour of start time.");
            }
        }

        var meetingRoom = booking.Room;
        if (!IsBookingValid(meetingRoom, booking.GeorgianDate, request.StartTime, request.EndTime))
        {
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Invalid booking time or duration.");
        }


        var lockKey = GetLockKey(request.RoomId, booking.GeorgianDate);
        var roomLock = _roomLocks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));

        await roomLock.WaitAsync(cancellationToken);

        try
        {
            var hasOverlap = await _roomBookingRepository.AnyAsync(x => x.RoomId == request.RoomId
                                                                        && x.GeorgianDate == booking.GeorgianDate
                                                                        && x.Status != BookingStatus.Cancelled
                                                                        && x.Id != request.BookingId
                                                                        && (x.StartTime < request.EndTime && request.StartTime < x.EndTime));
            if (hasOverlap)
            {
                return BoolResponse.Error(ErrorCode.ValidationError, message: "The room is already booked for the specified time.");
            }
            var userBookings = await _roomBookingRepository.FindManyAsync(x => x.UserId == request.UserId
                                                                                 && x.GeorgianDate == booking.GeorgianDate
                                                                                 && x.Status != BookingStatus.Cancelled
                                                                                 && x.Id != request.BookingId);

            var totalBookedMinutes = userBookings.Sum(x => x.BillableMinutes);
            int duration = (int)(request.EndTime - request.StartTime).TotalMinutes;
            if (totalBookedMinutes + duration > _meetingRoomConfig.UserMaxReservedMinutesPerDay)
            {
                return BoolResponse.Error(ErrorCode.ValidationError, message: "You have exceeded the maximum booking duration for booking date.");
            }

            booking.StartTime = request.StartTime;
            booking.EndTime = request.EndTime;
            booking.BillableMinutes = duration;
            booking.TotalAmountRial = (duration / 60m) * booking.BasePricePerHourAtBooking;
            booking.UpdatedAt = DateTime.UtcNow;

            await _roomBookingRepository.UpdateAsync(booking);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return BoolResponse.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking {BookingId}.", request.BookingId);
            return BoolResponse.Error(ErrorCode.ServerError, message: "An error occurred while updating the booking.");
        }
        finally
        {
            roomLock.Release();
        }

    }

    private static string GetLockKey(int roomId, DateOnly date) => $"{roomId}_{date}";

    private static bool IsBookingValid(MeetingRoom meetingRoom, DateOnly date, TimeSpan startTime, TimeSpan endTime)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        if (today.AddDays(14) < date || date < today)
        {
            return false;
        }

        var dailyStart = meetingRoom.DailyStartTime;
        var dailyEnd = meetingRoom.DailyEndTime;

        if (startTime < dailyStart || endTime > dailyEnd)
        {
            return false;
        }
        var duration = endTime - startTime;
        if (duration <= TimeSpan.FromMinutes(30) || duration >= TimeSpan.FromMinutes(meetingRoom.MaxBookingDurationMinutes))
        {
            return false;
        }
        return true;
    }
}
