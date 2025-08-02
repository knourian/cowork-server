using Microsoft.Extensions.Logging;

using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Core.Domain.Notifications.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Application.Base.Services;
public class OutboxService : IOutboxService, IScopedLifetime
{
    private readonly IOutboxRepository _outboxRepository;
    private readonly ILogger<OutboxService> _logger;

    public OutboxService(IOutboxRepository outboxRepository, ILogger<OutboxService> logger)
    {
        _outboxRepository = outboxRepository;
        _logger = logger;
    }

    public async Task AddEventAsync(OutboxEventType type, string payload, int priority = 0)
    {
        var outboxEvent = new OutboxEvent(type, payload)
        {
            Priority = priority
        };

        await _outboxRepository.AddAsync(outboxEvent);
        await _outboxRepository.SaveChangesAsync();
    }

    public Task<List<OutboxEvent>> GetPendingEventsAsync(int batchSize)
    {
        return _outboxRepository.GetPendingEventsAsync(batchSize);
    }

    public Task MarkAsProcessedAsync(Guid eventId)
    {
        return _outboxRepository.MarkAsProcessedAsync(eventId);
    }

    public Task MarkAsFailedAsync(Guid eventId, Exception ex)
    {
        return _outboxRepository.MarkAsFailedAsync(eventId, ex);
    }
}
