using Application.Abstractions.Messaging;

namespace Application.Transactions.Create;

public class CreateTransactionCommand : ICommand<Guid>
{
    public decimal Amount { get; set; }
    public string Sender { get; set; }
    public string Receiver { get; set; }
}
