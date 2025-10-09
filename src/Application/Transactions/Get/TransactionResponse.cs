namespace Application.Transactions.Get;

public sealed class TransactionResponse
{
    public Guid TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Sender { get; set; }
    public string Receiver { get; set; }
    public DateTime CreatedAt { get; set; }
}
