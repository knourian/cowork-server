using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Notifications.Contracts;
public interface IEventProcessorFactory
{
    IEventProcessor GetProcessor(OutboxEventType eventType);
}
