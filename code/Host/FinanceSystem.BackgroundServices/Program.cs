using FinanceSystem.BackgroundServices;
using FinanceSystem.BackgroundServices.ServiceExtensions;
using Serilog;
using Shared.Serilog;

const string appName = "FinanceSystem.BackgroundServices";

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? string.Empty;

Log.Logger = SerilogFactory.CreateLogger(appName, environment);

try
{
	var builder = WebApplication.CreateBuilder(args);

	if (builder.Environment.IsProduction())
	{
		builder.Configuration.AddEnvironmentVariables();
	}
	else
	{
		builder.Services.AddWorkerOptions(builder.Configuration);
	}

	builder.Services.AddSharedServices();

	builder.Services.AddHostedServices();

	builder.Services.AddMessageBroker(builder.Configuration);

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