namespace FinanceSystem.Interface.Messages.Payments;

public record PaymentSucceeded(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
