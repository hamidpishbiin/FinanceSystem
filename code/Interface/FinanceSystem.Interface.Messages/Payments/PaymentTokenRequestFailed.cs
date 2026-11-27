namespace FinanceSystem.Interface.Messages.Payments;

public record PaymentTokenRequestFailed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
