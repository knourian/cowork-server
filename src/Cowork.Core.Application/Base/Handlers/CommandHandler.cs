using MediatR;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Application.Base.Handlers;

public abstract class CommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    protected readonly IUnitOfWork _unitOfWork;
    protected CommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public abstract Task<TResponse> Handle(TCommand request, CancellationToken cancellationToken);
}