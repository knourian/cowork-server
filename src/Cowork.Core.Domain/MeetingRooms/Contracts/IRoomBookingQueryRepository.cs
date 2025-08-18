
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Contracts;
public interface IRoomBookingQueryRepository : IBaseQueryRepository<RoomBooking, long>
{
    Task<List<RoomBookingDto>> GetRoomBookingsAsync(int roomId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);
    Task<(List<UserRoomBookingDto>, int)> GetUserRoomBookingsAsync(long userId, int pageNumber, int size, CancellationToken cancellationToken);
}
