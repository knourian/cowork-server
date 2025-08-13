using System.Collections.Concurrent;

using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Commands;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;

using DNTPersianUtils.Core;

using Microsoft.Extensions.Logging;

namespace CoWork.Core.Application.MeetingRooms.Commands;
public class BookMeetingRoomCommandHandler : CommandHandler<BookMeetingRoomCommand, BoolResponse>
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _roomLocks = new();

    private readonly IRoomBookingCommandRepository _roomBookingRepository;
    private readonly IMeetingRoomCommandRepository _meetingRoomRepository;
    private readonly ILogger<BookMeetingRoomCommandHandler> _logger;
    public BookMeetingRoomCommandHandler(IUnitOfWork unitOfWork,
                                         IRoomBookingCommandRepository roomBookingRepository,
                                         ILogger<BookMeetingRoomCommandHandler> logger,
                                         IMeetingRoomCommandRepository meetingRoomRepository) : base(unitOfWork)
    {
        _roomBookingRepository = roomBookingRepository;
        _logger = logger;
        _meetingRoomRepository = meetingRoomRepository;
    }

    public override async Task<BoolResponse> Handle(BookMeetingRoomCommand request, CancellationToken cancellationToken)
    {
        var meetingRoom = await _meetingRoomRepository.GetByIdAsync(request.RoomId);

        if (meetingRoom == null)
        {
            _logger.LogError("Meeting room with ID {RoomId} not found.", request.RoomId);
            return BoolResponse.Error(ErrorCode.NotFound, message: "Meeting room not found.");
        }

        if (!meetingRoom.IsActive)
        {
            return BoolResponse.Error(ErrorCode.BadRequest, message: "Meeting room is not active");
        }

        if (!IsBookingValid(meetingRoom, request.Date, request.StartTime, request.EndTime))
        {
            return BoolResponse.Error(ErrorCode.ValidationError, message: "Invalid booking time or duration.");
        }

        var lockKey = GetLockKey(request.RoomId, request.Date);
        var roomLock = _roomLocks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));

        await roomLock.WaitAsync(cancellationToken);

        try
        {
            var hasOverlap = await _roomBookingRepository.AnyAsync(x => x.RoomId == request.RoomId
                                                                        && x.GeorgianDate == request.Date
                                                                        && x.Status != BookingStatus.Cancelled
                                                                        && (x.StartTime < request.EndTime && request.StartTime < x.EndTime));

            if (hasOverlap)
            {
                return BoolResponse.Error(ErrorCode.ValidationError, message: "The room is already booked for the specified time.");
            }

            var booking = new RoomBooking
            {
                RoomId = request.RoomId,
                UserId = request.UserId,
                GeorgianDate = request.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                PersianDate = request.Date.ToShortPersianDateString(),
                BasePricePerHourAtBooking = meetingRoom.BasePricePerHour,
                BillableMinutes = (int)(request.EndTime - request.StartTime).TotalMinutes,
                CreatedAt = DateTime.UtcNow,
                Status = BookingStatus.Confirmed
            };

            await _roomBookingRepository.AddAsync(booking, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            roomLock.Release();
        }

        return BoolResponse.Success(true);
    }

    private static string GetLockKey(int roomId, DateOnly date) =>
        $"{roomId}_{date}";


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
