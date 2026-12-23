using System.Reflection;
using Autofac;
using FinanceSystem.Persistence;
using Shared.Bootstrap;

namespace FinanceSystem.Bootstrap;

public static class RegisterConsumerModule
{
    public static void AddConsumerModule(
        this ContainerBuilder builder,
        string connectionString)
    {
        builder.AddFramework(connectionString, null, PersistenceAssemblyReference.Assembly);

        builder.RegisterModule(new ConsumerModule());
    }
}
