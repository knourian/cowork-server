using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Application.Tests.Base.Repositories;

public abstract class BaseInMemoryCommandRepository<T, TKey> : IBaseCommandRepository<T, TKey>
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

    public Task<T> GetByIdAsync(TKey id, params Expression<Func<T, object>>[] includes)
    {
        _dataStore.TryGetValue(id, out var entity);
        return Task.FromResult(entity!);
    }

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_dataStore.Values.AsEnumerable());
    }

    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
    {
        var compiledExpression = expression.Compile();
        var result = _dataStore.Values.FirstOrDefault(compiledExpression);
        return Task.FromResult(result!);
    }

    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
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

    public Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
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

    public Task<T> AddAsync(T item, CancellationToken cancellationToken = default)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }
        _dataStore[item.Id] = item;
        return Task.FromResult(item);
    }

    public Task<T> AddOrUpdateAsync(T item, CancellationToken cancellationToken = default)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }
        if (!_dataStore.TryAdd(item.Id, item))
        {
            _dataStore[item.Id] = item;
        }

        return Task.FromResult(item);
    }

    public Task AddRangeAsync(IEnumerable<T> items, CancellationToken cancellationToken = default)
    {
        if (items?.Any() != true)
        {
            throw new ArgumentNullException(nameof(items));
        }
        foreach (var item in items)
        {
            _dataStore[item.Id] = item;
        }
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(TKey id)
    {
        _dataStore.Remove(id);
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(T item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        _dataStore.Remove(item.Id);
        return Task.FromResult(true);
    }

    public Task RemoveRangeAsync(IEnumerable<T> items)
    {
        if (items?.Any() != true)
        {
            throw new ArgumentNullException(nameof(items));
        }
        foreach (var item in items)
        {
            _dataStore.Remove(item.Id);
        }
        return Task.CompletedTask;
    }

    public Task<T> UpdateAsync(T item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }
        if (_dataStore.ContainsKey(item.Id))
        {
            _dataStore[item.Id] = item;
            return Task.FromResult(item);
        }
        throw new KeyNotFoundException($"Item with ID {item.Id} not found.");
    }

    public Task<bool> UpdateRangeAsync(IEnumerable<T> items)
    {
        if (items?.Any() != true)
        {
            throw new ArgumentNullException(nameof(items));
        }
        foreach (var item in items)
        {
            if (_dataStore.ContainsKey(item.Id))
            {
                _dataStore[item.Id] = item;
            }
            else
            {
                throw new KeyNotFoundException($"Item with ID {item.Id} not found.");
            }
        }
        return Task.FromResult(true);
    }
}
