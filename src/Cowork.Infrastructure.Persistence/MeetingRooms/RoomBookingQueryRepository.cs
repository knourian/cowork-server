
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Infrastructure.Persistence.Base.Repositories;

using Microsoft.EntityFrameworkCore;

namespace CoWork.Infrastructure.Persistence.MeetingRooms;
public class RoomBookingQueryRepository : BaseQueryRepository<RoomBooking, long>, IRoomBookingQueryRepository, IScopedLifetime
{
    public RoomBookingQueryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<List<RoomBookingDto>> GetRoomBookingsAsync(int roomId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        var query = await DbSet.AsNoTracking().Include(x => x.OwnerUser).Where(x => x.RoomId == roomId &&
                                       x.GeorgianDate < endDate &&
                                       x.GeorgianDate > startDate)
            .OrderBy(x => x.GeorgianDate).ThenBy(x => x.StartTime)
            .Select(x => new RoomBookingDto
            {
                Id = x.Id,
                BookingDate = x.GeorgianDate,
                PersianDate = x.PersianDate,
                StartTime = x.StartTime.ToString(@"hh\:mm"),
                EndTime = x.EndTime.ToString(@"hh\:mm"),
                UserId = x.UserId,
                AvatarUrl = x.OwnerUser.AvatarUrl,
                UserName = x.OwnerUser.DisplayName
            })
            .ToListAsync(cancellationToken);

        return query;
    }
}
