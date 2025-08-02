using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

using CoWork.Infrastructure.Persistence.Extensions;

namespace CoWork.Infrastructure.Persistence.Base.DataAccess;

public class EntitiesInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<EntitiesInterceptor> _logger;

    public EntitiesInterceptor(ILogger<EntitiesInterceptor> logger)
    {
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);

        BeforeSaveTriggers(eventData.Context);

        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);

        BeforeSaveTriggers(eventData.Context);

        return ValueTask.FromResult(result);
    }

    private void BeforeSaveTriggers(DbContext context)
    {
        ValidateEntities(context);
    }

    private void ValidateEntities(DbContext context)
    {
        var errors = context?.GetValidationErrors();
        if (errors.IsNullOrEmpty())
        {
            return;
        }

        _logger.LogError(errors);

        throw new InvalidOperationException(errors);
    }
}