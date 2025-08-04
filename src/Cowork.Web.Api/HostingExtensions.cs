using CoWork.Core.Application;
using CoWork.Core.Application.Base.Behaviors;
using CoWork.Core.Application.Identity.Commands;
using CoWork.Core.Domain;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Framework;
using CoWork.Framework.AspNetCore.Middlewares;
using CoWork.Infrastructure.Persistence;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.FileProviders;

using Serilog;

namespace CoWork.Web.Api;

public static class HostingExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        builder.Services.Configure<SiteSetting>(option => builder.Configuration.Bind(option));
        var siteSettings = builder.Services.GetSiteSettings();

        builder.Services.AddControllers(opt =>
        {
            var policy = new AuthorizationPolicyBuilder()
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .Build();
            opt.Filters.Add(new AuthorizeFilter(policy));
        });

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwagger();

        builder.Services.AddAuth(siteSettings);

        builder.Services.AddCustomMapping();

        builder.Services.AddCachingServices(siteSettings);

        builder.Services.AddFileStorage(builder.Configuration);

        builder.Services.AddDatabase(siteSettings);

        builder.Services.AddApplicationServices(siteSettings);

        builder.Services.AddValidators();
        builder.Services.AddEventInfrastructure();

        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
            cfg.RegisterServicesFromAssemblies(typeof(LoginUserCommand).Assembly);
            cfg.RegisterServicesFromAssemblies(typeof(LoginUserCommandHandler).Assembly);
#if DEBUG
            cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));
#endif
            cfg.AddOpenBehavior(typeof(QueryCachingBehavior<,>));
            cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
            cfg.AddOpenBehavior(typeof(DomainEventBehavior<,>));
        });

        builder.Services.AddCoWork(option =>
        {
            option.AddExceptionHandler()
                .AddUserInfo()
                .AddMvcApplicationDiscoveryService();
        });

        builder.Services.ConfigureHealthChecks(siteSettings);

        builder.Services.AddBackGroundWorkers();

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        try
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseRouting();
            app.UseCors(x =>
            {
                var allowedOrigins = app.Configuration.GetValue<string>("AllowedHosts");
                if (allowedOrigins!.Equals("*", StringComparison.InvariantCulture))
                {
                    x.AllowAnyOrigin();
                }
                else
                {
                    x.WithOrigins(allowedOrigins.Split(";", StringSplitOptions.RemoveEmptyEntries)).AllowCredentials();
                }

                x.AllowAnyMethod().AllowAnyHeader();
            });
            app.UseMiddleware<ExceptionHandlerMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapHealthChecks("/healthz", new HealthCheckOptions
            {
                ResultStatusCodes =
                {
                    [HealthStatus.Healthy] = StatusCodes.Status200OK,
                    [HealthStatus.Degraded] = StatusCodes.Status302Found,
                    [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
                },
            });

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads")),
                RequestPath = "/uploads"
            });

            app.Map("/",
                () =>
                    $"{Assembly.GetExecutingAssembly().GetName().Name} Version {Assembly.GetExecutingAssembly().GetName().Version} is ready ({app.Environment.EnvironmentName})");
            app.MapControllers();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unhandled exception\n{Message}", ex.Message);
        }

        return app;
    }
}