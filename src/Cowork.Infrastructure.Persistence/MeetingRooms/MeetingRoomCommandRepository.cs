using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Infrastructure.Persistence.Base.Repositories;

namespace CoWork.Infrastructure.Persistence.MeetingRooms;
public class MeetingRoomCommandRepository : BaseCommandRepository<MeetingRoom, int>, IMeetingRoomCommandRepository, IScopedLifetime
{
    public MeetingRoomCommandRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }
}
