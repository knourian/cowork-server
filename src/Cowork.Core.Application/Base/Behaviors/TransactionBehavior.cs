using MediatR;

using Microsoft.Extensions.Logging;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Application.Base.Behaviors;

public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ITransactionalCommand<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger;

    public TransactionBehavior(IUnitOfWork unitOfWork,
        ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        try
        {
            _unitOfWork.BeginTransaction();
            var response = await next(cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _unitOfWork.CommitTransaction();

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogException($"An error occurred while processing the request of type {typeof(TRequest).Name}", ex);
            _unitOfWork.RollBackTransaction();
            throw;
        }
    }
}