using Serilog;

namespace FinanceSystem.Consumers.ServiceExtensions;

public static class SharedServicesExtensions
{
    public static void AddSharedServices(this IServiceCollection services)
    {
        services.AddSerilog();
    }
}
