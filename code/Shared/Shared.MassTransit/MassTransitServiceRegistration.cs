using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Shared.Core.Messaging;

namespace Shared.MassTransit;

public static class MassTransitServiceRegistration
{
    public static IServiceCollection AddMassTransitMessaging(
        this IServiceCollection services,
        string host,
        ushort port,
        string virtualHost,
        string username,
        string password)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((_, cfg) =>
            {
                cfg.Host(host, port, virtualHost, h =>
                {
                    h.Username(username);
                    h.Password(password);
                });
            });
        });

        services.Configure<MassTransitHostOptions>(o => o.WaitUntilStarted = true);

        services.AddSingleton<IIntegrationEventPublisher, IntegrationEventPublisher>();

        return services;
    }
}
