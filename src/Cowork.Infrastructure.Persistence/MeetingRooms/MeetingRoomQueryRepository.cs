
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Infrastructure.Persistence.Base.Repositories;

using Microsoft.EntityFrameworkCore;

namespace CoWork.Infrastructure.Persistence.MeetingRooms;
public class MeetingRoomQueryRepository : BaseQueryRepository<MeetingRoom, int>, IMeetingRoomQueryRepository, IScopedLifetime
{
    public MeetingRoomQueryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<List<MeetingRoomDto>> GetRooms(CancellationToken cancellationToken)
    {
        var query = await DbSet.AsNoTracking()
            .Include(mr => mr.Attributes)
            .Include(mr => mr.Images)
            .Select(mr => new MeetingRoomDto
            {
                Id = mr.Id,
                Name = mr.Name,
                Description = mr.Description,
                StartTime = mr.DailyStartTime.ToString(@"hh\:mm"),
                EndTime = mr.DailyEndTime.ToString(@"hh\:mm"),
                Attributes = mr.Attributes.Select(x => x.Value).ToList(),
                Images = mr.Images.OrderBy(x => x.Order).Select(x => x.Url).ToList(),
            }).ToListAsync(cancellationToken);

        return query;
    }
}
