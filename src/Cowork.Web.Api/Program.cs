using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.IdentityModel.Tokens;

using CoWork.Infrastructure.Persistence.Extensions;
using CoWork.Web.Api;

using Serilog;


var appName = $"{Assembly.GetExecutingAssembly().GetName().Name} ({Assembly.GetExecutingAssembly().GetName().Version})";

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

Log.Information("{AppName} Starting Up....", appName);

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, lc) =>
    {
        lc.ReadFrom.Configuration(context.Configuration);
        lc.Filter.ByExcluding(logEvent => logEvent.Exception is SecurityTokenExpiredException);
    });

    builder.Host.UseDefaultServiceProvider((context, options) =>
    {
        options.ValidateScopes = true;
        options.ValidateOnBuild = true;
    });

    var app = builder
        .ConfigureServices()
        .ConfigurePipeline();
    ConfigureDatabase(app);
    await app.StartAsync();

    var server = app.Services.GetService<IServer>();
    var addressFeature = server!.Features.Get<IServerAddressesFeature>();

    foreach (var address in addressFeature!.Addresses)
    {
        Console.WriteLine("Kestrel is listening on address: " + address);
    }

    await app.WaitForShutdownAsync();
}
catch (Exception ex) when (ex.GetType().Name is not "StopTheHostException")
{
    // https://github.com/dotnet/runtime/issues/60600
    Log.Fatal(ex, "{AppName} Unhandled exception", appName);
}
finally
{
    Log.Information("{AppName} Shut down complete", appName);
    await Log.CloseAndFlushAsync();
}

void ConfigureDatabase(IApplicationBuilder app)
{
    app.ApplicationServices.InitializeDb();
}