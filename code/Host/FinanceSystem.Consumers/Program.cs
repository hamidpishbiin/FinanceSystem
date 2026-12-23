using Autofac.Extensions.DependencyInjection;
using FinanceSystem.Bootstrap;
using FinanceSystem.Consumers;
using FinanceSystem.Consumers.Options;
using FinanceSystem.Consumers.ServiceExtensions;
using Serilog;
using Shared.Serilog;

const string appName = "FinanceSystem.Consumers";

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? string.Empty;

Log.Logger = SerilogFactory.CreateLogger(appName, environment);

try
{
    var builder = Host.CreateApplicationBuilder(args);

    builder.Services.AddSharedServices();

    if (builder.Environment.IsProduction())
    {
        builder.Configuration.AddEnvironmentVariables();
    }
    else
    {
        builder.Services.AddServicesOptions(builder.Configuration);
    }

    builder.Services.AddMessageBroker(builder.Configuration);

    var connectionString = builder.Configuration.GetSection(ConnectionStrings.SectionName).Get<ConnectionStrings>();

    builder.ConfigureContainer(new AutofacServiceProviderFactory(),
        configure =>
        {
            configure.AddConsumerModule(connectionString.DefaultConnection);
        });

    var host = builder.Build();

    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The host {AppName} terminated unexpectedly", appName);
    throw;
}
finally
{
    Log.Information("Shutting down host {AppName}", appName);
    Log.CloseAndFlush();
}
