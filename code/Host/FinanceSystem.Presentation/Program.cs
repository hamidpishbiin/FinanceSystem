using Autofac;
using Autofac.Extensions.DependencyInjection;
using FinanceSystem.Application.Contracts.Gateways;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using FinanceSystem.Bootstrap;
using FinanceSystem.Persistence;
using FinanceSystem.Psp;
using FinanceSystem.Saman;
using FinanceSystem.Presentation;
using FinanceSystem.Security;
using Serilog;
using Shared.Core;
using Shared.Serilog;
using Scalar.AspNetCore;

const string appName = "FinanceSystem.Service";

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? string.Empty;

Log.Logger = SerilogFactory.CreateLogger(appName, environment!);
try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    builder.Services.RegisterLocalization();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddAuthorization();
    builder.Services.AddHttpClient();
    builder.Services.AddPspHttpClients();
    builder.Services.AddSerilog();

    LoadEnvFileInProduction(builder);

    builder.Services.AddOpenApi();

    builder.AddCORS();

    builder.Services.AddScoped<IUserResolver, UserResolver>();

    builder.AddAuthenticationByJwtToken();


    builder.Services.AddOptions<ConnectionStrings>()
        .Bind(builder.Configuration.GetSection(ConnectionStrings.SectionName));

    builder.Services.AddOptions<PspOptions>()
        .Bind(builder.Configuration.GetSection(PspOptions.SectionName));

    builder
        .Services
        .AddOptions<PaymentResultPageConfig>()
        .Bind(builder.Configuration.GetSection(PaymentResultPageConfig.SectionName));


    var connectionStrings = builder.Configuration.GetSection(ConnectionStrings.SectionName).Get<ConnectionStrings>()
        ?? throw new InvalidOperationException($"Configuration section '{ConnectionStrings.SectionName}' is missing.");

    if (string.IsNullOrWhiteSpace(connectionStrings.DefaultConnection))
        throw new InvalidOperationException($"{ConnectionStrings.SectionName}:DefaultConnection is required.");

    if (string.IsNullOrWhiteSpace(connectionStrings.ReadOnlyConnection))
        throw new InvalidOperationException($"{ConnectionStrings.SectionName}:ReadOnlyConnection is required.");

    builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
        builder.AddModule(
            connectionStrings.DefaultConnection,
            connectionStrings.ReadOnlyConnection,
            PersistenceAssemblyReference.Assembly,
            SamanAssemblyReference.Assembly));

    builder.Host.UseSerilog();

    builder.Services.AddHealthChecks();





    var app = builder.Build();



    var locOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
    app.UseRequestLocalization(locOptions.Value);
    app.UseCors(RegisterCORSExtensions.CORSName);
    app.UseRouting();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandlerMiddleware();
    }

    //if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle($"{appName} API")
                .WithTheme(ScalarTheme.BluePlanet)
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
        });

    }

    app.MapHealthChecks("/health/live");

    app.MapHealthChecks("/health/ready",
        new HealthCheckOptions
        {
            Predicate = x => x.Tags.Contains("ready")
        });

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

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

void LoadEnvFileInProduction(WebApplicationBuilder webApplicationBuilder)
{

    if (!webApplicationBuilder.Environment.IsProduction()) return;

    var envPath = Environment.GetEnvironmentVariable("FINANCESYSTEM_ENV_FILE") ?? "/etc/financesystem/.env";

    if (!File.Exists(envPath))
    {
        throw new InvalidOperationException($"Env file not found at path '{envPath}'");
    }

    DotNetEnv.Env.Load(envPath);

    webApplicationBuilder.Configuration.AddEnvironmentVariables();
}
