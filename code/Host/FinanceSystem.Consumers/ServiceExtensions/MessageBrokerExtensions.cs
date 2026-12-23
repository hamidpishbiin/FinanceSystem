using FinanceSystem.Consumers.Options;
using MassTransit;
using Shared.MassTransit;

namespace FinanceSystem.Consumers.ServiceExtensions;

public static class MessageBrokerExtensions
{
    public static void AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqOptions = new RabbitMqOptions();

        configuration.GetSection(RabbitMqOptions.SectionName).Bind(rabbitMqOptions);

        services.AddMassTransitMessaging(
            host: rabbitMqOptions.Host,
            port: rabbitMqOptions.Port,
            virtualHost: rabbitMqOptions.VirtualHost,
            username: rabbitMqOptions.Username,
            password: rabbitMqOptions.Password,
            configure: x => x.AddConsumers(ConsumersAssemblyReference.Assembly));
    }
}
