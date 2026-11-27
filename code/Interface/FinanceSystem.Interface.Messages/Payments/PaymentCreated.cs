namespace FinanceSystem.Interface.Messages.Payments;

public record PaymentCreated(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
