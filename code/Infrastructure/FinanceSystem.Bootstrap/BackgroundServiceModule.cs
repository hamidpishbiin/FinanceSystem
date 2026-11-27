using Autofac;
using FinanceSystem.Domain.Contract;
using FinanceSystem.Persistence.Repositories;

namespace FinanceSystem.Bootstrap;

public class BackgroundServiceModule : Module
{
    override protected void Load(ContainerBuilder builder)
    {
        builder
            .RegisterType<DomainEventRepository>()
            .As<IDomainEventRepository>()
            .InstancePerLifetimeScope();
    }
}
