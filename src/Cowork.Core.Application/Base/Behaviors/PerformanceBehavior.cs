using MediatR;

using Microsoft.Extensions.Logging;

using CoWork.Core.Domain.Common;
using CoWork.Framework.Contracts;

namespace CoWork.Core.Application.Base.Behaviors;

public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly Stopwatch _timer;
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly IUserInfo _currentUserService;

    public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
        IUserInfo currentUserService)
    {
        _timer = new Stopwatch();
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _timer.Start();

        var response = await next(cancellationToken);

        _timer.Stop();

        var elapsedMilliseconds = _timer.ElapsedMilliseconds;

        if (elapsedMilliseconds <= ConstantSetting.LongRunningRequestMilliseconds)
        {
            return response;
        }

        var requestName = typeof(TRequest).Name;
        var userId = _currentUserService.UserIdString ?? string.Empty;
        var message = $"Long Running Request: {requestName}";
#pragma warning disable S2629 // Logging templates should be constant
        _logger.LogWarning(message + " ({ElapsedMilliseconds} milliseconds) {@UserId} {@Request}", elapsedMilliseconds, userId, request);

        return response;
    }
}