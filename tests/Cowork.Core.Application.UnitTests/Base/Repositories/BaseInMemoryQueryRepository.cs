using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Application.Tests.Base.Repositories;

public abstract class BaseInMemoryQueryRepository<T, TKey> : IBaseQueryRepository<T, TKey>
    where T : BaseEntity<TKey>
    where TKey : IEquatable<TKey>
{
    protected readonly Dictionary<TKey, T> _dataStore = new();
    private bool _disposedValue;

    public Task<T> GetByIdAsync(TKey id)
    {
        _dataStore.TryGetValue(id, out var entity);
        return Task.FromResult(entity!);
    }

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.Values.AsEnumerable());
    }

    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
    {
        var compiledExpression = expression.Compile();
        var result = _dataStore.Values.FirstOrDefault(compiledExpression);
        return Task.FromResult(result!);
    }

    public Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression)
    {
        var compiledExpression = expression.Compile();
        var results = _dataStore.Values.Where(compiledExpression);
        return Task.FromResult(results.AsEnumerable());
    }

    public Task<bool> IsExistsAsync(TKey id)
    {
        return Task.FromResult(_dataStore.ContainsKey(id));
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
    {
        var compiledExpression = expression.Compile();
        return Task.FromResult(_dataStore.Values.Any(compiledExpression));
    }

    public Task<int> CountAsync(Expression<Func<T, bool>> expression)
    {
        var compiledExpression = expression.Compile();
        return Task.FromResult(_dataStore.Values.Count(compiledExpression));
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                _dataStore.Clear();
            }

            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);

        GC.SuppressFinalize(this);
    }
}
