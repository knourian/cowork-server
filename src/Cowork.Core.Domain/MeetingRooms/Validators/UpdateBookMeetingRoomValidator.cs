using CoWork.Core.Domain.MeetingRooms.Dtos;

using FluentValidation;

namespace CoWork.Core.Domain.MeetingRooms.Validators;
public class UpdateBookMeetingRoomValidator : AbstractValidator<UpdateMeetingRoomBookingRequest>
{
    public UpdateBookMeetingRoomValidator()
    {
        RuleFor(x => x.RoomId)
            .GreaterThan(0)
            .WithMessage("Room ID must be greater than 0.");
        RuleFor(x => x.BookingId)
            .GreaterThan(0)
            .WithMessage("Booking ID must be greater than 0.");
        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be greater than start time.");
        RuleFor(x => x.StartTime)
            .LessThanOrEqualTo(TimeSpan.FromHours(23))
            .WithMessage("Start time must be less than or equal to 23:00.");
        RuleFor(x => x.EndTime)
            .LessThanOrEqualTo(TimeSpan.FromHours(23))
            .WithMessage("End time must be less than or equal to 23:00.");
    }
}
