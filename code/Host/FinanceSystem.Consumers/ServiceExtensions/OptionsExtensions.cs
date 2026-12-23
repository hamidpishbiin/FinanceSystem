using FinanceSystem.Consumers.Options;

namespace FinanceSystem.Consumers.ServiceExtensions;

public static class OptionsExtensions
{
    public static void AddServicesOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRabbitMqOptions(configuration);
    }

    private static void AddRabbitMqOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.Host),
                "RabbitMq Host cannot be null or white space")
            .Validate(
                o => o.Port != 0,
                "RabbitMq Port cannot be zero")
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.VirtualHost),
                "RabbitMq VirtualHost cannot be null or white space")
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.Username),
                "RabbitMq Username cannot be null or white space")
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.Password),
                "RabbitMq Password cannot be null or white space")
            .ValidateOnStart();

        services
            .AddOptions<ConnectionStrings>()
            .Bind(configuration.GetSection(ConnectionStrings.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.DefaultConnection), "Connection string cannot be empty")
            .ValidateOnStart();
    }
}
