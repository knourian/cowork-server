using CoWork.Core.Domain.Notifications.Entities;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Notifications.Contracts;

public interface IOutboxService
{
    Task AddEventAsync(OutboxEventType type, string payload, int priority = 0);
    Task<List<OutboxEvent>> GetPendingEventsAsync(int batchSize);
    Task MarkAsProcessedAsync(Guid eventId);
    Task MarkAsFailedAsync(Guid eventId, Exception ex);
}