namespace FinanceSystem.Application.Contracts.Payments.Command;

public class PrepareTopUpCommand : PaymentCommand
{
    public decimal Amount { get; set; }
    public int? PspCode { get; set; }
}
