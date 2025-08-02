using Microsoft.Extensions.DependencyInjection;

using CoWork.Framework.Events.Base;
using CoWork.Framework.Events.Contracts;

namespace CoWork.Infrastructure.Persistence.Events;
public class DomainEventPublisher : IDomainEventPublisher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task Publish<TDomainEvent>(TDomainEvent domainEvent) where TDomainEvent : IDomainEvent
    {

        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = _serviceProvider.GetServices(handlerType);
        var tasks = handlers.Select(handler =>
        {
            var method = handlerType.GetMethod("Handle");
            return (Task)method.Invoke(handler, [domainEvent, CancellationToken.None]);
        });

        await Task.WhenAll(tasks);
    }
}
