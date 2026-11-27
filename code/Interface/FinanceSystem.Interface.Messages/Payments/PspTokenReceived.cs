namespace FinanceSystem.Interface.Messages.Payments;

public record PspTokenReceived(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
