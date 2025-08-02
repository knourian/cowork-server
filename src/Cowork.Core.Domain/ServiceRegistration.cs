using FluentValidation;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Validators;

namespace CoWork.Core.Domain;

public static class ServiceRegistration
{
    public static SiteSetting GetSiteSettings(this IServiceCollection services)
    {
        var provider = services.BuildServiceProvider();
        var siteSettingsOptions = provider.GetService<IOptionsSnapshot<SiteSetting>>();
        var siteSettings = siteSettingsOptions.Value;
        return siteSettings;
    }

    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
        return services;
    }
}