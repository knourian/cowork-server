using MediatR;

namespace CoWork.Framework.MediatR.Contracts;

public interface ICommand;

public interface ICommand<out TResponse> : IRequest<TResponse>, ICommand;