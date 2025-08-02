using MediatR;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Framework.Events.Contracts;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Application.Base.Behaviors;
public class DomainEventBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventPublisher _domainEventPublisher;

    public DomainEventBehavior(IUnitOfWork unitOfWork, IDomainEventPublisher domainEventPublisher)
    {
        _unitOfWork = unitOfWork;
        _domainEventPublisher = domainEventPublisher;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Execute the next handler in the pipeline
        var response = await next(cancellationToken);

        // Dispatch domain events
        var domainEvents = _unitOfWork.GetDomainEvents();

        foreach (var domainEvent in domainEvents)
        {
            await _domainEventPublisher.Publish(domainEvent);
        }

        return response;
    }
}
