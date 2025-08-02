using System.Security.Claims;
using System.Security.Principal;
using System.Text;

using CoWork.Core.Application;
using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Framework.AspNetCore.Swagger;
using CoWork.Framework.Web;
using CoWork.Web.Api.BackgroundWorker;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using Unchase.Swashbuckle.AspNetCore.Extensions.Extensions;

namespace CoWork.Web.Api;

public static class ServiceRegistration
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                BearerFormat = "JWT",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                Description = "Please Provide Valid Token",
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme
                        }
                    },
                    Array.Empty<string>()
                }
            });
            options.AddEnumsWithValuesFixFilters(o =>
            {
                // add schema filter to fix enums (add 'x-enumNames' for NSwag or its alias from XEnumNamesAlias) in schema
                o.ApplySchemaFilter = true;

                // alias for replacing 'x-enumNames' in swagger document
                o.XEnumNamesAlias = "x-enum-varnames";

                // alias for replacing 'x-enumDescriptions' in swagger document
                o.XEnumDescriptionsAlias = "x-enum-descriptions";

                // add parameter filter to fix enums (add 'x-enumNames' for NSwag or its alias from XEnumNamesAlias) in schema parameters
                o.ApplyParameterFilter = true;

                // add document filter to fix enums displaying in swagger document
                o.ApplyDocumentFilter = true;

                // add descriptions from DescriptionAttribute or xml-comments to fix enums (add 'x-enumDescriptions' or its alias from XEnumDescriptionsAlias for schema extensions) for applied filters
                o.IncludeDescriptions = true;

                // add remarks for descriptions from xml-comments
                o.IncludeXEnumRemarks = true;

                // get descriptions from DescriptionAttribute then from xml-comments
                o.DescriptionSource = DescriptionSources.DescriptionAttributesThenXmlComments;

                o.NewLine = Environment.NewLine;
            });

            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "CoWork Api"
            });

            List<string> xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly)
                .ToList();
            xmlFiles.ForEach(xmlFile => options.IncludeXmlComments(xmlFile));

            options.UseAllOfToExtendReferenceSchemas();

            options.SchemaFilter<ResponseTypeSchemaFilter>();
        });

        return services;
    }

    [SuppressMessage("Security", "CA5404:Do not disable token validation checks")]
    public static IServiceCollection AddAuth(this IServiceCollection services, SiteSetting siteSetting)
    {
        var secret = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(siteSetting.JwtConfig.Secret));

        var tokenValidationParams = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = secret,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero
        };
        services.AddSingleton(tokenValidationParams);

        services.AddIdentityServices();


        services.AddAuthentication(options =>
            {
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(jwt =>
            {
                jwt.RequireHttpsMetadata = false;
                jwt.SaveToken = true;
                jwt.TokenValidationParameters = tokenValidationParams;
                jwt.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger(nameof(JwtBearerEvents));
                        logger.LogException("Authentication failed.", context.Exception);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var tokenValidatorService =
                             context.HttpContext.RequestServices.GetRequiredService<ITokenValidatorService>();
                        return tokenValidatorService.ValidateAsync(context);
                    },
                    OnMessageReceived = context =>
                    {
                        var authHeader = context.Request.Headers.Authorization.ToString();

                        if (!authHeader.IsNullOrEmpty() && AuthenticationHeaderValue.TryParse(authHeader, out var headerValue))
                        {
                            context.Token = headerValue.Parameter;
                        }
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger(nameof(JwtBearerEvents));
                        logger.LogDebug("OnChallenge error {Error} , {ErrorDescription}", context.Error, context.ErrorDescription);
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            var defaultAuthorizationPolicyBuilder =
                new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme);
            defaultAuthorizationPolicyBuilder = defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();
            options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();


            options.AddPolicy(ConstantPolicies.DynamicPermission, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.Requirements.Add(new DynamicPermissionRequirement());
            });
        });
        return services;
    }

    public static IServiceCollection AddCustomMapping(this IServiceCollection services)
    {
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

        services.AddScoped<IPrincipal>(provider =>
            provider.GetRequiredService<IHttpContextAccessor>()?.HttpContext?.User ??
            ClaimsPrincipal.Current);


        return services;
    }

    public static IServiceCollection AddBackGroundWorkers(this IServiceCollection services)
    {
        services.AddHostedService<OutboxProcessor>();
        return services;
    }

    public static void ConfigureHealthChecks(this IServiceCollection services, SiteSetting siteSetting)
    {
        services.AddHealthChecks()
            .AddSqlServer(siteSetting.ConnectionStrings.DefaultConnection, healthQuery: "select 1", name: "SQL Server", failureStatus: HealthStatus.Unhealthy, tags: ["Feedback", "Database"]);
    }
}