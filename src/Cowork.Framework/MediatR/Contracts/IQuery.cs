using MediatR;

namespace CoWork.Framework.MediatR.Contracts;

public interface IQuery;
public interface IQuery<out TResponse> : IRequest<TResponse>, IQuery
{
}