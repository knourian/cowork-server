using MediatR;

using Microsoft.Extensions.Logging;

using CoWork.Framework.Contracts;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Application.Base.Behaviors;

public class QueryCachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICachedQuery
    where TResponse : BaseResponse
{
    private readonly ICachedService _cacheService;
    private readonly ILogger<QueryCachingBehavior<TRequest, TResponse>> _logger;

    public QueryCachingBehavior(ICachedService cacheService,
        ILogger<QueryCachingBehavior<TRequest, TResponse>> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        TResponse cachedResult = await _cacheService.GetAsync<TResponse>(request.CacheKey, cancellationToken);

        var requestName = typeof(TRequest).Name;
        if (!cachedResult.IsNull())
        {
            _logger.LogDebug("cache hit for {RequestName}", requestName);
            return cachedResult;
        }

        _logger.LogDebug("cache miss for {RequestName}", requestName);

        var result = await next(cancellationToken);

        if (result.IsSuccess)
        {
            await _cacheService.SetAsync(request.CacheKey, result, request.Expiration, cancellationToken);
            _logger.LogDebug("Cached result for {RequestName} with key {CacheKey}", requestName, request.CacheKey);
        }

        return result;
    }
}