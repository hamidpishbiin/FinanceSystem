using Shared.MassTransit;

namespace FinanceSystem.Consumers.Contracts;

public record OrderCancelled(string ReferenceId) : BaseConsumerContract;
