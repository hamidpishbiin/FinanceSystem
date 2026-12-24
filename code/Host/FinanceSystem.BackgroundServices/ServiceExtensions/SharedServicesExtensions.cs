using FinanceSystem.BackgroundServices.Options;
using FinanceSystem.BackgroundServices.Outbox;
using Microsoft.Extensions.Options;
using Npgsql;
using Shared.Core;
using Shared.Serilog;

namespace FinanceSystem.BackgroundServices.ServiceExtensions;

public static class SharedServicesExtensions
{
	public static void AddSharedServices(this IServiceCollection services)
	{
		services.AddSingleton<ILoggerService, SeriloggerService>();

		services.AddSingleton(sp =>
		{
			var cs = sp.GetRequiredService<IOptions<ConnectionStrings>>().Value;

			return NpgsqlDataSource.Create(cs.DefaultConnection);
		});

		services.AddSingleton<OutboxRepository>();
	}
}