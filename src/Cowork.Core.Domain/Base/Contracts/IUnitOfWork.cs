using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.Events.Base;

namespace CoWork.Core.Domain.Base.Contracts;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = new());
    IDbContextTransaction BeginTransaction();
    void CommitTransaction();
    void RollBackTransaction();
    DbSet<T> GetDbSet<T>() where T : class, IEntity;

    Task ExecuteStoredProcedureAsync(string storedProcedureName, Dictionary<string, object> parameters);

    Task<IQueryable<T>> ExecuteStoredProcedureWithResultAsync<T>(string storedProcedureName,
        Dictionary<string, object> parameters);

    IQueryable<T> ExecuteSqlQuery<T>(string sqlQuery, Dictionary<string, object> parameters);

    Task<int> ExecuteSqlRawAsync(string sqlQuery, Dictionary<string, object> parameters);

    List<IDomainEvent> GetDomainEvents();
}