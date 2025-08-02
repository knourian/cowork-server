using MediatR;

using Microsoft.Extensions.DependencyInjection;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.AspNetCore.Middlewares;
using CoWork.Framework.AspNetCore.Mvc;
using CoWork.Framework.Contracts;
using CoWork.Framework.Web;

using Scrutor;

namespace CoWork.Framework;

public static class HostingExtension
{
    public static IServiceCollection AddCoWork(this IServiceCollection services,
        Action<CoWorkOptions> CoWorkOptionConfigure)
    {
        var CoWorkOptions = new CoWorkOptions(services);

        CoWorkOptionConfigure?.Invoke(CoWorkOptions);
        services.AddSingleton(CoWorkOptions);

        services.Scan(scan => scan.FromApplicationDependencies()
            .AddClasses(classes => classes.AssignableTo<IScopedLifetime>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo<ISingletonLifetime>())
            .As<ISingletonLifetime>()
            .WithSingletonLifetime()
            .AddClasses(classes => classes.AssignableTo<ITransientLifetime>())
            .As<ITransientLifetime>()
            .WithTransientLifetime()
            .AddClasses(delegate (IImplementationTypeFilter type) { type.AssignableTo(typeof(IRequestHandler<,>)); })
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        return services;
    }

    public static CoWorkOptions AddExceptionHandler(this CoWorkOptions CoWorkOptions)
    {
        CoWorkOptions.Services.AddSingleton<ExceptionHandlerMiddleware>();
        return CoWorkOptions;
    }
    public static CoWorkOptions AddUserInfo(this CoWorkOptions CoWorkOptions)
    {
        CoWorkOptions.Services.AddTransient<IUserInfo, UserInfo>();
        return CoWorkOptions;
    }

    public static CoWorkOptions AddMvcApplicationDiscoveryService(this CoWorkOptions CoWorkOptions)
    {
        CoWorkOptions.Services.AddSingleton<IMvcActionsDiscoveryService, MvcActionsDiscoveryService>();
        return CoWorkOptions;
    }



}