using Microsoft.EntityFrameworkCore;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Base.Repositories;

public abstract class BaseCommandRepository<T, TKey> : IScopedLifetime, IBaseCommandRepository<T, TKey>
    where T : BaseEntity<TKey> where TKey : IEquatable<TKey>
{
    protected readonly DbSet<T> DbSet;
    protected readonly IUnitOfWork UnitOfWork;

    protected BaseCommandRepository(IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);

        UnitOfWork = unitOfWork;
        DbSet = unitOfWork.GetDbSet<T>();
    }

    public Task<bool> IsExistsAsync(TKey id) => DbSet.AnyAsync(x => x.Id.Equals(id));

    public Task<bool> AnyAsync(Expression<Func<T, bool>> expression) => DbSet.AnyAsync(expression);

    public Task<int> CountAsync(Expression<Func<T, bool>> expression) => DbSet.CountAsync(expression);

    public async Task<T> GetByIdAsync(TKey id) => await DbSet.FindAsync(id);
    public async Task<T> GetByIdAsync(TKey id, params Expression<Func<T, object>>[] includes)
    {
        var query = DbSet.AsQueryable();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.AsSplitQuery().FirstOrDefaultAsync(e => e.Id.Equals(id));
    }

    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression) => DbSet.FirstOrDefaultAsync(expression);
    public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
    {
        var query = DbSet.AsQueryable();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.AsSplitQuery().FirstOrDefaultAsync(expression);
    }

    public Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression) =>
        Task.Run(() => DbSet.Where(expression).AsEnumerable());

    public Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
    {
        var query = DbSet.AsQueryable();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return Task.FromResult(query.AsSplitQuery().Where(expression).AsEnumerable());
    }

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.Run(() => DbSet.AsEnumerable(), cancellationToken);

    public async Task<T> AddAsync(T item, CancellationToken cancellationToken = default)
    {
        var entry = await DbSet.AddAsync(item, cancellationToken);

        return entry.Entity;
    }

    public async Task<T> AddOrUpdateAsync(T item, CancellationToken cancellationToken = default)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        TKey key = item.Id;

        var isExists = await IsExistsAsync(key);
        if (!isExists)
        {
            return await AddAsync(item, cancellationToken);
        }

        var entry = DbSet.Attach(item);
        entry.State = EntityState.Modified;
        return entry.Entity;
    }

    public async Task AddRangeAsync(IEnumerable<T> items, CancellationToken cancellationToken = default)
    {
        await DbSet.AddRangeAsync(items, cancellationToken);
    }

    public async Task<bool> RemoveAsync(TKey id)
    {
        var isExists = await IsExistsAsync(id);
        if (!isExists)
        {
            throw new InvalidOperationException($"No Entity Found Using {id}");
        }

        var item = await GetByIdAsync(id);

        DbSet.Remove(item);

        return true;
    }

    public async Task<bool> RemoveAsync(T item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        TKey key = item.Id;

        var isExists = await IsExistsAsync(key);

        if (!isExists)
        {
            throw new InvalidOperationException($"No Entity Found");
        }

        DbSet.Remove(item);

        return true;
    }

    public Task RemoveRangeAsync(IEnumerable<T> items)
    {
        return Task.Run(() => DbSet.RemoveRange(items));
    }

    public Task<T> UpdateAsync(T item)
    {
        var entry = DbSet.Attach(item);
        entry.State = EntityState.Modified;

        return Task.Run(() => entry.Entity);
    }

    public Task<bool> UpdateRangeAsync(IEnumerable<T> items)
    {
        items
            .ToList()
            .ForEach(i =>
            {
                var entry = DbSet.Attach(i);
                entry.State = EntityState.Modified;
            });

        return Task.Run(() => true);
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected IQueryable<T> GetQueryable() => DbSet.AsQueryable();

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnitOfWork.Dispose();
        }
    }
}