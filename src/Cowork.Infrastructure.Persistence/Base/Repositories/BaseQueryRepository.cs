using Microsoft.EntityFrameworkCore;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Base.Repositories;

public abstract class BaseQueryRepository<T, TKey> : IScopedLifetime, IBaseQueryRepository<T, TKey>
    where T : BaseEntity<TKey> where TKey : IEquatable<TKey>
{
    protected readonly DbSet<T> DbSet;
    protected readonly IUnitOfWork UnitOfWork;

    protected BaseQueryRepository(IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);

        UnitOfWork = unitOfWork;
        DbSet = unitOfWork.GetDbSet<T>();
    }

    public Task<bool> IsExistsAsync(TKey id) => DbSet.AsNoTracking().AnyAsync(x => x.Id.Equals(id));

    public Task<bool> AnyAsync(Expression<Func<T, bool>> expression) => DbSet.AsNoTracking().AnyAsync(expression);

    public Task<int> CountAsync(Expression<Func<T, bool>> expression) => DbSet.AsNoTracking().CountAsync(expression);

    public Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression) =>
        Task.Run(() => DbSet.AsNoTracking().Where(expression).AsEnumerable());

    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression) =>
        DbSet.AsNoTracking().FirstOrDefaultAsync(expression);

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken) =>
        Task.Run(() => DbSet.AsNoTracking().AsEnumerable(), cancellationToken);

    public async Task<T> GetByIdAsync(TKey id) => await DbSet.FindAsync(id);

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected IQueryable<T> GetQueryable() => DbSet.AsQueryable().AsNoTracking();

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnitOfWork.Dispose();
        }
    }
}