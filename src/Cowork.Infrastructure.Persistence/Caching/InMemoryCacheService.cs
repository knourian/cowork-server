using Microsoft.Extensions.Caching.Memory;

using CoWork.Framework.Contracts;

namespace CoWork.Infrastructure.Persistence.Caching;

public class InMemoryCacheService : ICachedService
{
    private readonly IMemoryCache _cache;

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<T> GetAsync<T>(string cacheKey, CancellationToken cancellationToken)
    {
        _cache.TryGetValue(cacheKey, out T value);
        return Task.FromResult(value);
    }

    public Task SetAsync<TResponse>(string cacheKey, TResponse result, TimeSpan? expiration,
        CancellationToken cancellationToken)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration,
            SlidingExpiration = expiration.HasValue ? TimeSpan.FromMinutes(expiration.Value.TotalMinutes / 2) : null
        };

        _cache.Set(cacheKey, result, options);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string cacheKey, CancellationToken cancellationToken)
    {
        _cache.Remove(cacheKey);
        return Task.CompletedTask;
    }
}