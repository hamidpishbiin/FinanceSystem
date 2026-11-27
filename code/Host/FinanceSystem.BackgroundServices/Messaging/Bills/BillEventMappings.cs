using FinanceSystem.Interface.Messages.Bills;

namespace FinanceSystem.BackgroundServices.Messaging.Bills;

public static class BillEventMappings
{
    public static BillCreated ToIntegrationEvent(Domain.Contract.Bills.BillCreated domainModel)
    {
        return new BillCreated(domainModel.EventId, domainModel.CreatedAtUtc, domainModel.BillId);
    }
}
