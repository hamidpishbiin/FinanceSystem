using FinanceSystem.Consumers.Contracts;
using FinanceSystem.Interface.Contracts.Payments.Services;
using MassTransit;
using Shared.Core;
using Shared.Core.Messaging;
using Shared.MassTransit;

namespace FinanceSystem.Consumers.Consumers;

public class OrderCancelledConsumer(
    IInboxRepository inboxRepository,
    ILoggerService logger,
    IPaymentFacadeService paymentFacadeService) : ConsumerBase<OrderCancelled>(inboxRepository, logger)
{
    override protected async Task ConsumeMessage(ConsumeContext<OrderCancelled> context)
    {
        await paymentFacadeService.RefundPayment(context.Message.ReferenceId, context.CancellationToken);
    }
}
