using Microsoft.Extensions.Caching.Distributed;

using CoWork.Framework.Contracts;

namespace CoWork.Infrastructure.Persistence.Caching;

public class RedisCacheService : ICachedService
{
    private readonly IDistributedCache _cache;

    public RedisCacheService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> GetAsync<TResponse>(string cacheKey, CancellationToken cancellationToken)
    {
        var cachedData = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (cachedData.IsNullOrEmpty())
        {
            return default;
        }

        // ReSharper disable once AssignNullToNotNullAttribute
        return JsonSerializer.Deserialize<TResponse>(cachedData);
    }

    public async Task SetAsync<TResponse>(string cacheKey, TResponse result, TimeSpan? expiration,
        CancellationToken cancellationToken)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration,
            SlidingExpiration = expiration.HasValue ? TimeSpan.FromMinutes(expiration.Value.TotalMinutes / 2) : null
        };

        var serializedData = JsonSerializer.Serialize(result);
        await _cache.SetStringAsync(cacheKey, serializedData, options, cancellationToken);
    }

    public async Task RemoveAsync(string cacheKey, CancellationToken cancellationToken)
    {
        await _cache.RemoveAsync(cacheKey, cancellationToken);
    }
}