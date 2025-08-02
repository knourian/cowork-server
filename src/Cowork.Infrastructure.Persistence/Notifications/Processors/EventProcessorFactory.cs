using Microsoft.Extensions.DependencyInjection;

using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Framework.Events.Base;

namespace CoWork.Infrastructure.Persistence.Notifications.Processors;
public class EventProcessorFactory : IEventProcessorFactory
{
    private readonly IServiceProvider _serviceProvider;

    public EventProcessorFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IEventProcessor GetProcessor(OutboxEventType eventType)
    {
        return eventType switch
        {
            OutboxEventType.Notification => _serviceProvider.GetRequiredService<NotificationEventProcessor>(),
            OutboxEventType.RecordEvent => _serviceProvider.GetRequiredService<RecordEventProcessor>(),
            _ => throw new NotSupportedException($"Unsupported event type: {eventType}")
        };
    }
}