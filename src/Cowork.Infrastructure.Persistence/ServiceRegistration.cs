using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Framework.Contracts;
using CoWork.Framework.Events.Contracts;
using CoWork.Framework.Notifications.Contracts;
using CoWork.Framework.ObjectStorage.Contracts;
using CoWork.Infrastructure.Persistence.Base.DataAccess;
using CoWork.Infrastructure.Persistence.Caching;
using CoWork.Infrastructure.Persistence.Events;
using CoWork.Infrastructure.Persistence.Identity;
using CoWork.Infrastructure.Persistence.Identity.Roles;
using CoWork.Infrastructure.Persistence.Identity.Users;
using CoWork.Infrastructure.Persistence.Notifications.Processors;
using CoWork.Infrastructure.Persistence.Notifications.Services;
using CoWork.Infrastructure.Persistence.ObjectStorage;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoWork.Infrastructure.Persistence;

public static class ServiceRegistration
{
    public static IServiceCollection AddCachingServices(this IServiceCollection services,
        SiteSetting siteSetting)
    {
        if (siteSetting.CachingConfig.UseRedis)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = siteSetting.CachingConfig.RedisConfig.Host;
                options.InstanceName = siteSetting.CachingConfig.RedisConfig.InstanceName;
            });
            services.AddSingleton<ICachedService, RedisCacheService>();
        }
        else
        {
            services.AddMemoryCache();
            services.AddSingleton<ICachedService, InMemoryCacheService>();
        }

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, SiteSetting siteSetting)
    {
        services.AddSingleton<EntitiesInterceptor>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IIdentityDbInitializer, IdentityDbInitializer>();

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
                options.UseSqlServer(siteSetting.ConnectionStrings.DefaultConnection, optionBuilder =>
                {
                    optionBuilder.CommandTimeout((int)TimeSpan.FromMinutes(siteSetting.ConnectionStrings.CommandTimeout).TotalSeconds);
                    optionBuilder.UseCompatibilityLevel(120);
                })
                .AddInterceptors(serviceProvider.GetRequiredService<EntitiesInterceptor>())
                .ConfigureWarnings(w => w.Log(RelationalEventId.MultipleCollectionIncludeWarning))
                .EnableDetailedErrors()
                ).AddLogging();

        services = AddIdentityStores(services);

        return services;
    }

    private static IServiceCollection AddIdentityStores(IServiceCollection services)
    {
        services.AddScoped<RoleStore<Role, ApplicationDbContext, long, UserRole, RoleClaim>, ApplicationRoleStore>();

        services
            .AddScoped<UserStore<User, Role, ApplicationDbContext, long, UserClaim, UserRole, UserLogin, UserToken,
                RoleClaim>, ApplicationUserStore>();

        services.AddScoped<ITokenStore, TokenStore>();

        return services;
    }

    public static IServiceCollection AddFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDirectoryManager, DirectoryManager>();
        services.AddSingleton<IFileStorage, FileStorage>();

        return services;
    }

    public static IServiceCollection AddEventInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IEmailService, EmailService>();

        // Register factories
        services.AddSingleton<NotificationEventStrategyFactory>(provider =>
        {
            var strategies = provider.GetServices<INotificationEventStrategy>();
            return new NotificationEventStrategyFactory(strategies);
        });

        services.AddSingleton<RecordEventStrategyFactory>(provider =>
        {
            var strategies = provider.GetServices<IRecordEventStrategy>();
            return new RecordEventStrategyFactory(strategies);
        });

        services.AddSingleton<IEventProcessorFactory, EventProcessorFactory>();
        services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

        return services;
    }
}