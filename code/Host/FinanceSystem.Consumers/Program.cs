using Autofac;
using Autofac.Extensions.DependencyInjection;
using FinanceSystem.Bootstrap;
using FinanceSystem.Consumers.Options;
using FinanceSystem.Consumers.ServiceExtensions;
using Serilog;
using Shared.Serilog;

const string appName = "FinanceSystem.Consumers";

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? string.Empty;

Log.Logger = SerilogFactory.CreateLogger(appName, environment);

try
{
    var builder = WebApplication.CreateBuilder(args);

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

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    builder.Host.ConfigureContainer<ContainerBuilder>(
        configure =>
        {
            configure.AddConsumerModule(connectionString.DefaultConnection);
        });

    var app = builder.Build();

    app.Run();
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
