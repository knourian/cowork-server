namespace CoWork.Framework.MediatR.Contracts;

public interface ITransactionalCommand : ICommand;

public interface ITransactionalCommand<out TResponse> : ICommand<TResponse>;