using Microsoft.EntityFrameworkCore;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Core.Domain.Notifications.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Notifications.Repositories;
public class OutboxRepository : IOutboxRepository, IScopedLifetime
{
    private readonly IUnitOfWork _unitOfWork;
    protected readonly DbSet<OutboxEvent> DbSet;

    public OutboxRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        DbSet = unitOfWork.GetDbSet<OutboxEvent>();
    }

    public async Task AddAsync(OutboxEvent outboxEvent)
    {
        await DbSet.AddAsync(outboxEvent);
    }

    public async Task<List<OutboxEvent>> GetPendingEventsAsync(int batchSize)
    {
        return await DbSet
            .Where(e => e.Status.HasFlag(OutboxEventStatus.Pending))
            .OrderByDescending(e => e.Priority)
            .Take(batchSize)
            .ToListAsync();
    }

    public async Task MarkAsProcessedAsync(Guid id)
    {
        var eventToUpdate = await DbSet.FirstOrDefaultAsync(e => e.Id == id);
        if (eventToUpdate == null)
        {
            throw new InvalidOperationException($"Outbox event with ID {id} not found.");
        }

        eventToUpdate.Status = OutboxEventStatus.Done;
        eventToUpdate.ProcessedAt = DateTime.UtcNow;
    }

    public async Task MarkAsFailedAsync(Guid id, Exception ex)
    {
        var eventToUpdate = await DbSet.FirstOrDefaultAsync(e => e.Id == id);
        if (eventToUpdate == null)
        {
            throw new InvalidOperationException($"Outbox event with ID {id} not found.");
        }

        eventToUpdate.Status |= OutboxEventStatus.Failed;
        eventToUpdate.ErrorMessage = ex.Message;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _unitOfWork.SaveChangesAsync();
    }
}
