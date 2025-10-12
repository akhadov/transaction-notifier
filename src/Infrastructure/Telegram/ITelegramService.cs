namespace Infrastructure.Telegram;

public interface ITelegramService
{
    Task<bool> SendMessageAsync(string message, CancellationToken cancellationToken = default);
}