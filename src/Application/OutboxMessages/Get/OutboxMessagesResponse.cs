namespace Application.OutboxMessages.Get;

public class OutboxMessagesResponse
{
    public Guid Id { get; set; }

    //public DateTime OccurredOnUtc { get; set; }

    public string Type { get; set; }

    public string Content { get; set; }

    public DateTime? ProcessedOnUtc { get; set; }

    public string? Error { get; set; }
}
