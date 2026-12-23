using FinanceSystem.Consumers.Contracts;
using FinanceSystem.Interface.Contracts.Payments.Services;
using MassTransit;
using Shared.Core;
using Shared.Core.Messaging;

namespace FinanceSystem.Consumers.Consumers;

public class OrderCancelledConsumer(
    ILoggerService logger,
    IInboxRepository inboxRepository,
    IPaymentFacadeService paymentFacadeService) : IConsumer<OrderCancelled>
{
    public async Task Consume(ConsumeContext<OrderCancelled> context)
    {
        logger.Information($"Received event with messageId {context.MessageId} and eventId {context.Message.EventId}");

        inboxRepository.Add(new Inbox()
        {
            EventId = context.Message.EventId,
            ConsumerName = nameof(OrderCancelledConsumer),
            ConsumedAt = DateTime.UtcNow
        });

        await paymentFacadeService.RefundPayment(context.Message.ReferenceId, context.CancellationToken);
    }
}
