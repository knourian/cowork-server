using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.Base.Contracts;

public interface IBaseQueryRepository<T, TKey> : IDisposable
    where T : BaseEntity<TKey>
    where TKey : IEquatable<TKey>
{
    Task<T> GetByIdAsync(TKey id);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken);
    Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
    Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression);
    Task<bool> IsExistsAsync(TKey id);
    Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
    Task<int> CountAsync(Expression<Func<T, bool>> expression);
}