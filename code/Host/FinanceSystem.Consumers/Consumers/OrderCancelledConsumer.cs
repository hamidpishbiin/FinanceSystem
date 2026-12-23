using FinanceSystem.Consumers.Contracts;
using MassTransit;
using Shared.Core;

namespace FinanceSystem.Consumers.Consumers;

public class OrderCreatedConsumer(ILoggerService logger) : IConsumer<OrderCancelled>
{
    public Task Consume(ConsumeContext<OrderCancelled> context)
    {
        logger.Information($"Received event with messageId {context.MessageId} and eventId {context.Message.EventId}");



        return Task.CompletedTask;
    }
}
