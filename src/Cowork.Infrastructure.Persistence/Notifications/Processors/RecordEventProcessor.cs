using Microsoft.Extensions.Logging;

using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Core.Domain.Notifications.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Events.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Processors;
public class RecordEventProcessor : IEventProcessor, IScopedLifetime
{
    private readonly RecordEventStrategyFactory _strategyFactory;
    private readonly ILogger<RecordEventProcessor> _logger;

    public RecordEventProcessor(
        RecordEventStrategyFactory strategyFactory,
        ILogger<RecordEventProcessor> logger)
    {
        _strategyFactory = strategyFactory;
        _logger = logger;
    }

    public async Task ProcessEventAsync(OutboxEvent outboxEvent)
    {
        var recordEvent = JsonSerializer.Deserialize<RecordEvent>(outboxEvent.Payload);

        if (recordEvent == null)
        {
            _logger.LogError("Failed to deserialize RecordEvent for Outbox event {EventId}", outboxEvent.Id);
            throw new InvalidOperationException("Invalid RecordEvent payload.");
        }

        try
        {
            var strategy = _strategyFactory.GetStrategy(recordEvent.EntityName);
            await strategy.ProcessAsync(recordEvent);
        }
        catch (NotSupportedException)
        {
#pragma warning disable S6667 // Logging in a catch clause should pass the caught exception as a parameter.
            _logger.LogWarning("Unsupported entity type: {EntityName}", recordEvent.EntityName);
#pragma warning restore S6667 // Logging in a catch clause should pass the caught exception as a parameter.
            throw;
        }
    }
}
