using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Infrastructure.Persistence.Base.Repositories;

namespace CoWork.Infrastructure.Persistence.MeetingRooms;
public class RoomBookingCommandRepository : BaseCommandRepository<RoomBooking, long>, IRoomBookingCommandRepository, IScopedLifetime
{
    public RoomBookingCommandRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }
}
