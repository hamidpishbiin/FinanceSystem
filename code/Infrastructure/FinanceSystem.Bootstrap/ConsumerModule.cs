using Autofac;
using FinanceSystem.Application.Contracts.Payments.Command;
using FinanceSystem.Application.Payments.CommandHandlers;
using FinanceSystem.Domain.Payments;
using FinanceSystem.Interface.Contracts.Payments.Services;
using FinanceSystem.Interface.WriteModel;
using FinanceSystem.Persistence;
using FinanceSystem.Persistence.Repositories;
using Shared.Application;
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

        builder
            .RegisterAssemblyTypes(PersistenceAssemblyReference.Assembly)
            .AssignableTo<IPaymentRepository>()
            .As<IPaymentRepository>()
            .InstancePerLifetimeScope();

        builder
            .RegisterType<RefundPaymentCommandHandler>()
            .As<ICommandHandler<RefundPaymentCommand>>()
            .InstancePerLifetimeScope();

        builder
            .RegisterType<PaymentFacadeService>()
            .As<IPaymentFacadeService>()
            .InstancePerLifetimeScope();
    }
}
