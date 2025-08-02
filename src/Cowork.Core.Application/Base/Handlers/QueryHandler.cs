using MediatR;

using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Application.Base.Handlers;

[SuppressMessage("Marker class", "S1694")]
public abstract class QueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public abstract Task<TResponse> Handle(TQuery request, CancellationToken cancellationToken);
}