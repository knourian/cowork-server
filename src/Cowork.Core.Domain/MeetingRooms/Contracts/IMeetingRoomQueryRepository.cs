
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Entities;

namespace CoWork.Core.Domain.MeetingRooms.Contracts;
public interface IMeetingRoomQueryRepository : IBaseQueryRepository<MeetingRoom, int>
{
    Task<List<MeetingRoomDto>> GetRooms(CancellationToken cancellationToken);
}
