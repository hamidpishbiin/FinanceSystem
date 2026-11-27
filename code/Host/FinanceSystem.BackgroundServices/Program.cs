using Autofac;
using Autofac.Extensions.DependencyInjection;
using FinanceSystem.BackgroundServices;
using FinanceSystem.Bootstrap;
using FinanceSystem.Persistence;
using Serilog;
using Shared.MassTransit;
using Shared.Serilog;

const string appName = "FinanceSystem.BackgroundServices";

Log.Logger = SerilogFactory.CreateLogger(appName);

try
{
    var builder = WebApplication.CreateBuilder(args);

    if (builder.Environment.IsProduction())
    {
        var envPath = Environment.GetEnvironmentVariable("FINANCESYSTEM_ENV_FILE") ?? "/etc/financesystem/.env";

        if (!File.Exists(envPath))
        {
            throw new InvalidOperationException($"Env file not found at path '{envPath}'");
        }

        DotNetEnv.Env.Load(envPath);

        builder.Configuration.AddEnvironmentVariables();
    }

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    builder.Services.AddHostedService<HeartbeatWorker>();

    builder.Services
        .AddOptions<EventDispatcherOptions>()
        .Bind(builder.Configuration.GetSection(EventDispatcherOptions.SectionName))
        .Validate(o => o.BatchSize > 0, "BatchSize should be greater than 0")
        .Validate(o => o.LockDurationInMinutes > 0, "LockDurationInMinutes should be greater than 0")
        .ValidateOnStart();

    var connectionStrings = builder.Configuration.GetSection(ConnectionStrings.SectionName).Get<ConnectionStrings>();

    if (connectionStrings == null)
    {
        throw new InvalidOperationException($"Configuration section '{ConnectionStrings.SectionName}' is missing.");
    }

    if (string.IsNullOrWhiteSpace(connectionStrings.DefaultConnection))
    {
        throw new InvalidOperationException($"{ConnectionStrings.SectionName}:DefaultConnection is required.");
    }

    if (string.IsNullOrWhiteSpace(connectionStrings.ReadOnlyConnection))
    {
        throw new InvalidOperationException($"{ConnectionStrings.SectionName}:ReadOnlyConnection is required.");
    }

    var rabbitMqOptions = builder.Configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>();

    if (rabbitMqOptions == null)
    {
        throw new InvalidOperationException($"Configuration section '{RabbitMqOptions.SectionName}' is missing.");
    }

    if (string.IsNullOrWhiteSpace(rabbitMqOptions.Host))
    {
        throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Host is required.");
    }

    if (string.IsNullOrWhiteSpace(rabbitMqOptions.Username))
    {
        throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Username is required.");
    }

    if (string.IsNullOrWhiteSpace(rabbitMqOptions.Password))
    {
        throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Password is required.");
    }

    builder.Services.AddMassTransitMessaging(
        host: rabbitMqOptions.Host,
        port: rabbitMqOptions.Port,
        virtualHost: rabbitMqOptions.VirtualHost,
        username: rabbitMqOptions.Username,
        password: rabbitMqOptions.Password);

    builder.Host
        .ConfigureContainer<ContainerBuilder>(builder =>
        {
            builder.AddBackgroundServiceModule(
                connectionStrings.DefaultConnection,
                connectionStrings.ReadOnlyConnection,
                PersistenceAssemblyReference.Assembly);
        });

    var app = builder.Build();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host of {App} terminated unexpectedly", appName);
    throw;
}
finally
{
    Log.Information("Shutting down web host for {App}", appName);
    Log.CloseAndFlush();
}

