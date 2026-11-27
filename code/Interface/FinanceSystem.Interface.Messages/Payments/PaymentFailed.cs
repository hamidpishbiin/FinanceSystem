namespace FinanceSystem.Interface.Messages.Payments;

public record PaymentFailed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
