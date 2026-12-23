using Autofac;
using FinanceSystem.Persistence.Repositories;
using Shared.Core.Messaging;

namespace FinanceSystem.Bootstrap;

public class ConsumerModule : Module
{
    override protected void Load(ContainerBuilder builder)
    {
        builder
            .RegisterType<InboxRepository>()
            .As<IInboxRepository>()
            .InstancePerLifetimeScope();
    }
}
