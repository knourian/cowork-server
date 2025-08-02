using CoWork.Core.Domain.Notifications.Entities;

namespace CoWork.Core.Domain.Notifications.Contracts;
public interface IOutboxRepository
{
    Task AddAsync(OutboxEvent outboxEvent);
    Task<List<OutboxEvent>> GetPendingEventsAsync(int batchSize);
    Task MarkAsProcessedAsync(Guid id);
    Task MarkAsFailedAsync(Guid id, Exception ex);
    Task<int> SaveChangesAsync();
}
