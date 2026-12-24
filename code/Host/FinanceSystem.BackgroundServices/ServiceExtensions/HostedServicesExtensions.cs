using FinanceSystem.BackgroundServices.Workers;

namespace FinanceSystem.BackgroundServices.ServiceExtensions;

public static class HostedServicesExtensions
{
	public static void AddHostedServices(this IServiceCollection services)
	{
		services.AddHostedService<IntegrationEventDispatcherWorker>();
	}
}