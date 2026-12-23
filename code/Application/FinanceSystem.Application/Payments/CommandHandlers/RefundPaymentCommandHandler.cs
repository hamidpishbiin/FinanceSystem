using FinanceSystem.Application.Contracts.Payments.Command;
using FinanceSystem.Domain.Payments;

namespace FinanceSystem.Application.Payments.CommandHandlers;

public class RefundPaymentCommandHandler(
    IPaymentRepository repository,
    IEventPublisher publisher,
    IEventListener listener)
    : PaymentCommandHandler<RefundPaymentCommand>(repository, publisher, listener), ITransactionalCommandHandler
{
    public override Task Handle(RefundPaymentCommand command, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
