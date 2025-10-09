using SharedKernel;

namespace Domain.Transactions;

public sealed class Transaction : Entity
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Sender { get; set; }
    public string Receiver { get; set; }
    public DateTime CreatedAt { get; set; }
}
