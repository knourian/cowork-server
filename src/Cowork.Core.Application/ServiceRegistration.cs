using CoWork.Core.Application.Identity.Services;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Infrastructure.Persistence.Identity.Roles;
using CoWork.Infrastructure.Persistence.Identity.Users;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CoWork.Core.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, SiteSetting siteSetting)
    {
        services.AddDynamicPermissions();
        services.AddEventServices();

        //services.AddScoped<IDomainEventHandler<SampleEvent>, SampleEventHandler>();
        return services;
    }

    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services.AddScoped<IApplicationRoleManager, ApplicationRoleManager>()
            .AddScoped<RoleManager<Role>, ApplicationRoleManager>()
            .AddScoped<IApplicationUserManager, ApplicationUserManager>()
            .AddScoped<UserManager<User>, ApplicationUserManager>()
            .AddScoped<IApplicationSignInManager, ApplicationSignInManager>()
            .AddScoped<SignInManager<User>, ApplicationSignInManager>()
            .AddScoped<ITokenValidatorService, TokenValidatorService>()
            .AddScoped<ITokenFactoryService, TokenFactoryService>()
            .AddScoped<ISecurityStampValidator, CustomSecurityStampValidator>()
            .AddScoped<SecurityStampValidator<User>, CustomSecurityStampValidator>();

        services
            .AddIdentity<User, Role>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddUserStore<ApplicationUserStore>()
            .AddUserManager<ApplicationUserManager>()
            .AddRoleStore<ApplicationRoleStore>()
            .AddRoleManager<ApplicationRoleManager>()
            .AddSignInManager<ApplicationSignInManager>()
            .AddDefaultTokenProviders();

        return services;
    }

    public static IServiceCollection AddDynamicPermissions(this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, DynamicPermissionsAuthorizationHandler>();

        services.AddScoped<ISecurityTrimmingService, SecurityTrimmingService>();

        return services;
    }


    public static IServiceCollection AddEventServices(this IServiceCollection services)
    {
        //services.AddScoped<INotificationEventStrategy, EmailNotificationStrategy>();
        //services.AddScoped<INotificationEventStrategy, InAppNotificationStrategy>();
        //services.AddScoped<IRecordEventStrategy, TenderStateHistoryStrategy>();

        return services;
    }


}