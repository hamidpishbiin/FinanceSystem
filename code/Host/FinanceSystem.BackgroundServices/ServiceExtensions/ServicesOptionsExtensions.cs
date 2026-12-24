using FinanceSystem.BackgroundServices.Options;

namespace FinanceSystem.BackgroundServices.ServiceExtensions;

public static class ServicesOptionsExtensions
{
	public static void AddWorkerOptions(this IServiceCollection services, IConfiguration configuration)
	{
		services
			.AddOptions<EventDispatcherOptions>()
			.Bind(configuration.GetSection(EventDispatcherOptions.SectionName))
			.Validate(o => o.BatchSize > 0, "BatchSize should be greater than 0")
			.Validate(o => o.LockDurationInMinutes > 0, "LockDurationInMinutes should be greater than 0")
			.Validate(o => o.PeriodicTimerInSeconds > 0, "PeriodicTimerInSeconds should be greater than 0")
			.Validate(o => o.MaxRetryCount > 0, "MaxRetryCount should be greater than 0")
			.Validate(o => o.RetryBaseDelayInSeconds > 0, "RetryBaseDelayInSeconds should be greater than 0")
			.Validate(o => o.RetryMaxDelayInSeconds > 0, "RetryMaxDelayInSeconds should be greater than 0")
			.Validate(o => o.RetryMaxDelayInSeconds >= o.RetryBaseDelayInSeconds, "RetryMaxDelayInSeconds should be greater than RetryBaseDelayInSeconds")
			.ValidateOnStart();

		services.AddOptions<ConnectionStrings>()
			.Bind(configuration.GetSection(ConnectionStrings.SectionName))
			.Validate(o => !string.IsNullOrWhiteSpace(o.DefaultConnection), "ConnectionStrings:DefaultConnection is required")
			.Validate(o => !string.IsNullOrWhiteSpace(o.ReadOnlyConnection), "ConnectionStrings:ReadOnlyConnection is required")
			.ValidateOnStart();
	}
}