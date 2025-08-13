using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Contracts;
public interface IRoomBookingCommandRepository : IBaseCommandRepository<RoomBooking, long>
{
}
