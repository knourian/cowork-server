using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.Base.Contracts;

public interface IBaseCommandRepository<T, TKey> : IDisposable
    where T : BaseEntity<TKey>
    where TKey : IEquatable<TKey>
{
    Task<T> GetByIdAsync(TKey id);
    Task<T> GetByIdAsync(TKey id, params Expression<Func<T, object>>[] includes);

    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
    Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes);
    Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression);
    Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes);
    Task<bool> IsExistsAsync(TKey id);
    Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
    Task<int> CountAsync(Expression<Func<T, bool>> expression);

    Task<T> AddAsync(T item, CancellationToken cancellationToken = default);
    Task<T> AddOrUpdateAsync(T item, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> items, CancellationToken cancellationToken = default);

    Task<bool> RemoveAsync(TKey id);
    Task<bool> RemoveAsync(T item);
    Task RemoveRangeAsync(IEnumerable<T> items);

    Task<T> UpdateAsync(T item);
    Task<bool> UpdateRangeAsync(IEnumerable<T> items);
}