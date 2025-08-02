namespace CoWork.Framework.Contracts;

public interface ICachedService
{
    Task<TResponse> GetAsync<TResponse>(string cacheKey, CancellationToken cancellationToken);

    Task SetAsync<TResponse>(string cacheKey, TResponse result, TimeSpan? expiration,
        CancellationToken cancellationToken);

    Task RemoveAsync(string cacheKey, CancellationToken cancellationToken);
}