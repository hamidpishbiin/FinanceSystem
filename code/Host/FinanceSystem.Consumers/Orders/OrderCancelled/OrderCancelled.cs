using Shared.MassTransit;

namespace FinanceSystem.Consumers.Orders.OrderCancelled;

public record OrderCancelled(string ReferenceId) : BaseConsumerContract;
