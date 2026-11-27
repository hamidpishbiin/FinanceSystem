namespace FinanceSystem.Interface.Messages.Payments;

public record PaymentReversed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
