using FinanceSystem.Application.Contracts.Payments.Command;
using FinanceSystem.Domain.Bills;
using FinanceSystem.Domain.Bills.Services;
using FinanceSystem.Domain.FinanceAccounts.DomainServices;
using FinanceSystem.Domain.LedgerEntries;
using FinanceSystem.Domain.Payments;

namespace FinanceSystem.Application.Bills.CommandHandlers;

public class PayWithWalletCommandHandler(
    IBillRepository repository,
    IEventPublisher publisher,
    IEventListener listener,
    BillEligibilityService billEligibilityService,
    FinanceAccountEligibilityService financeAccountEligibilityService,
    ILedgerEntryRepository ledgerEntryRepository,
    IPaymentRepository paymentRepository)
    : BillCommandHandler<PayWithWalletCommand>(repository, publisher, listener), ITransactionalCommandHandler
{
    public override async Task Handle(PayWithWalletCommand command, CancellationToken cancellationToken = default)
    {
        var bill = await billEligibilityService.GetBill(command.BillId, command.UserId, cancellationToken);

        var financeAccount = await financeAccountEligibilityService.GetEligibleAccountForWalletPurchaseAsync(command.UserId, command.FinanceAccountId, cancellationToken);

        var amount = bill.Amount;

        var payment = Payment.CreateWalletPurchasePayment(
            amount,
            command.UserId,
            bill.ServiceId.ToString(),
            bill.ReferenceId.ToString());

        await paymentRepository.AddAsync(payment);

        var ledgerEntry = LedgerEntry.CreateOutboundEntry(payment.Id, financeAccount.Id, amount);

        await ledgerEntryRepository.AddAsync(ledgerEntry);

        financeAccount.ApplyEntry(ledgerEntry, DateTimeOffset.UtcNow);

        await payment.MarkSucceeded(Publisher);
    }
}
