using System.Text;

using Microsoft.EntityFrameworkCore;

using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Framework.AspNetCore.DependencyInjection;

namespace CoWork.Infrastructure.Persistence.Extensions;

public static class DbContextExtensions
{
    public static string GetValidationErrors(this DbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var errors = new StringBuilder();

        var entities = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
            .Select(e => e.Entity);

        foreach (var entity in entities)
        {
            var validationContext = new ValidationContext(entity);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(entity, validationContext, validationResults, true))
            {
                foreach (var validationResult in validationResults)
                {
                    var names = validationResult.MemberNames.Aggregate((s1, s2) => $"{s1}, {s2}");
                    errors.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", names, validationResult.ErrorMessage);
                }
            }
        }

        return errors.ToString();
    }

    /// <summary>
    ///     Creates and seeds the database.
    /// </summary>
    public static void InitializeDb(this IServiceProvider serviceProvider)
    {
        serviceProvider.RunScopedService<IIdentityDbInitializer>(identityDbInitialize =>
        {
            identityDbInitialize.Initialize();
            identityDbInitialize.SeedData();
        });
    }
}