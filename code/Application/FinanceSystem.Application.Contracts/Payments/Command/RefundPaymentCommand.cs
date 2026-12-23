namespace FinanceSystem.Application.Contracts.Payments.Command;

public class RefundPaymentCommand : PaymentCommand
{
    public string PaymentId { get; set; } = string.Empty;
}
