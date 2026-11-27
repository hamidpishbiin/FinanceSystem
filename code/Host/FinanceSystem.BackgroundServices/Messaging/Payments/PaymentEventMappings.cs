using FinanceSystem.Interface.Messages.Payments;

namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public static class PaymentEventMappings
{
    public static PaymentCreated ToIntegrationEvent(Domain.Contract.Payments.PaymentCreated domainModel)
    {
        return new PaymentCreated(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }

    public static PaymentFailed ToIntegrationEvent(Domain.Contract.Payments.PaymentFailed domainModel)
    {
        return new PaymentFailed(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }

    public static PaymentReversed ToIntegrationEvent(Domain.Contract.Payments.PaymentReversed domainModel)
    {
        return new PaymentReversed(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }

    public static PaymentSucceeded ToIntegrationEvent(Domain.Contract.Payments.PaymentSucceeded domainModel)
    {
        return new PaymentSucceeded(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }

    public static PaymentTokenRequestFailed ToIntegrationEvent(Domain.Contract.Payments.PaymentTokenRequestFailed domainModel)
    {
        return new PaymentTokenRequestFailed(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }

    public static PspTokenReceived ToIntegrationEvent(Domain.Contract.Payments.PspTokenReceived domainModel)
    {
        return new PspTokenReceived(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.ReferenceId);
    }
}
