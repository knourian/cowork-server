using CoWork.Core.Domain.Notifications.Entities;

namespace CoWork.Core.Domain.Notifications.Contracts;
public interface IEventProcessor
{
    Task ProcessEventAsync(OutboxEvent outboxEvent);
}
