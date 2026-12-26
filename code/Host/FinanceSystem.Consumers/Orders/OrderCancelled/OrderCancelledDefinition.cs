using MassTransit;

namespace FinanceSystem.Consumers.Orders.OrderCancelled;

public class OrderCancelledConsumerDefinition : ConsumerDefinition<OrderCancelledConsumer>
{
    public OrderCancelledConsumerDefinition()
    {
        EndpointName = "finance-cancellation";
    }
}
