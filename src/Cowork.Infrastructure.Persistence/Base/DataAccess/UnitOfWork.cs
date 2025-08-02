using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Base.Entities;
using CoWork.Framework.Events.Base;

namespace CoWork.Infrastructure.Persistence.Base.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    private IDbContextTransaction _currentTransaction;
    private bool _disposedValue;

    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IDbContextTransaction BeginTransaction()
    {
        if (_currentTransaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        _currentTransaction = _dbContext.Database.BeginTransaction();
        return _currentTransaction;
    }

    public void CommitTransaction()
    {
        try
        {
            _dbContext.SaveChanges();
            _currentTransaction?.Commit();
        }
        finally
        {
            _currentTransaction?.Dispose();
            _currentTransaction = null;
        }
    }

    public void RollBackTransaction()
    {
        _currentTransaction?.Rollback();
        _currentTransaction?.Dispose();
        _currentTransaction = null;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public DbSet<T> GetDbSet<T>() where T : class, IEntity
    {
        return _dbContext.Set<T>();
    }

    public async Task ExecuteStoredProcedureAsync(string storedProcedureName, Dictionary<string, object> parameters)
    {
        var sqlParameters = parameters.Select(p => new SqlParameter(p.Key, p.Value)).ToArray();
        await ExecuteStoredProcedureAsync(storedProcedureName, sqlParameters);
    }

    public Task<IQueryable<T>> ExecuteStoredProcedureWithResultAsync<T>(string storedProcedureName,
        Dictionary<string, object> parameters)
    {
        var sqlParameters = parameters.Select(p => new SqlParameter(p.Key, p.Value)).ToArray();
        return Task.FromResult(ExecuteStoredProcedureWithResultAsync<T>(storedProcedureName, sqlParameters));
    }

    public IQueryable<T> ExecuteSqlQuery<T>(string sqlQuery, Dictionary<string, object> parameters)
    {
        var sqlParameters = parameters.Select(p => new SqlParameter(p.Key, p.Value)).ToArray();

        return ExecuteSqlQuery<T>(sqlQuery, sqlParameters);
    }

    public async Task<int> ExecuteSqlRawAsync(string sqlQuery, Dictionary<string, object> parameters)
    {
        var sqlParameters = parameters.Select(p => new SqlParameter(p.Key, p.Value)).ToArray();

        return await ExecuteSqlRawAsync(sqlQuery, sqlParameters);
    }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    private async Task<int> ExecuteSqlRawAsync(string sqlQuery, params SqlParameter[] parameters)
    {
        return await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery, [.. parameters]);
    }

    private async Task ExecuteStoredProcedureAsync(string storedProcedureName, params SqlParameter[] parameters)
    {
        var commandText = $"EXEC {storedProcedureName} ";
        var parameterNames = string.Join(", ", parameters.Select(p => $"@{p.ParameterName}"));
        commandText += parameterNames;

        await _dbContext.Database.ExecuteSqlRawAsync(commandText, [.. parameters]);
    }

    private IQueryable<T> ExecuteSqlQuery<T>(string sqlQuery, params SqlParameter[] parameters)
    {
        return _dbContext.Database.SqlQueryRaw<T>(sqlQuery, [.. parameters]);
    }

    private IQueryable<T> ExecuteStoredProcedureWithResultAsync<T>(string storedProcedureName,
        params SqlParameter[] parameters)
    {
        var commandText = $"EXEC {storedProcedureName} ";
        var parameterNames = string.Join(", ", parameters.Select(p => $"@{p.ParameterName}"));
        commandText += parameterNames;
        return _dbContext.Database.SqlQueryRaw<T>(commandText, [.. parameters]);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
        {
            return;
        }

        if (disposing)
        {
            _currentTransaction?.Dispose();
            _dbContext.Dispose();
        }

        _currentTransaction = null;

        _disposedValue = true;
    }

    public List<IDomainEvent> GetDomainEvents()
    {
        var domainEvents = new List<IDomainEvent>();

        var entries = _dbContext.ChangeTracker.Entries<IEntity>()
            .Select(x => x.Entity)
            .Where(x => x.DomainEvents.HasChild());

        foreach (var item in entries)
        {
            domainEvents.AddRange(item.DomainEvents);
            item.ClearDomainEvents(); // Clear domain events after collecting them
        }

        return domainEvents;
    }
}