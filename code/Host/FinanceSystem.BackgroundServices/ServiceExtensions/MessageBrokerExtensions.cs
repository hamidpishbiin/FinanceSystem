using FinanceSystem.BackgroundServices.Options;
using Shared.Core.Messaging;
using Shared.MassTransit;

namespace FinanceSystem.BackgroundServices.ServiceExtensions;

public static class MessageBrokerExtensions
{
	public static void AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
	{
		var rabbitMqOptions = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>();

		services.AddMassTransitMessaging(
			host: rabbitMqOptions!.Host,
			port: rabbitMqOptions.Port,
			virtualHost: rabbitMqOptions.VirtualHost,
			username: rabbitMqOptions.Username,
			password: rabbitMqOptions.Password);
	}
}