using Shared.MassTransit;

namespace FinanceSystem.Consumers.Contracts;

public record OrderCreated(string ReferenceId) : BaseConsumerContract;
