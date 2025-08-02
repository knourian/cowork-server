namespace CoWork.Framework.MediatR.Contracts;

public interface ICachedQuery
{
    string CacheKey { get; }
    TimeSpan? Expiration { get; }
}

public interface ICachedQuery<out TResponse> : IQuery<TResponse>, ICachedQuery;