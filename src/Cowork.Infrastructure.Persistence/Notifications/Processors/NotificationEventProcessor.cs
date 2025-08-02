using Microsoft.Extensions.Logging;

using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Core.Domain.Notifications.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Events.Models;

namespace CoWork.Infrastructure.Persistence.Notifications.Processors;
public class NotificationEventProcessor : IEventProcessor, IScopedLifetime
{
    private readonly NotificationEventStrategyFactory _strategyFactory;
    private readonly ILogger<NotificationEventProcessor> _logger;

    public NotificationEventProcessor(
        NotificationEventStrategyFactory strategyFactory,
        ILogger<NotificationEventProcessor> logger)
    {
        _strategyFactory = strategyFactory;
        _logger = logger;
    }

    public async Task ProcessEventAsync(OutboxEvent outboxEvent)
    {
        var notificationEvent = JsonSerializer.Deserialize<NotificationEvent>(outboxEvent.Payload);

        if (notificationEvent == null)
        {
            _logger.LogError("Failed to deserialize NotificationEvent for Outbox event {EventId}", outboxEvent.Id);
            throw new InvalidOperationException("Invalid NotificationEvent payload.");
        }

        try
        {
            var strategy = _strategyFactory.GetStrategy(notificationEvent.Channel);
            await strategy.ProcessAsync(notificationEvent);
        }
        catch (NotSupportedException)
        {
#pragma warning disable S6667 // Logging in a catch clause should pass the caught exception as a parameter.
            _logger.LogWarning("Unsupported notification type: {NotificationType}", notificationEvent.Channel);
#pragma warning restore S6667 // Logging in a catch clause should pass the caught exception as a parameter.
            throw;
        }
    }
}