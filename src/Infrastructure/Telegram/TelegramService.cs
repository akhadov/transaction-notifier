using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;

namespace Infrastructure.Telegram;

internal sealed class TelegramService(
    IOptions<TelegramOptions> telegramOptions,
    ILogger<TelegramService> logger) : ITelegramService
{
    private readonly TelegramOptions _telegramOptions = telegramOptions.Value;

    public async Task<bool> SendMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        try
        {
            var botClient = new TelegramBotClient(_telegramOptions.BotToken);

            await botClient.SendMessage(
                chatId: _telegramOptions.ChatId,
                text: message,
                cancellationToken: cancellationToken);

            return true;
        }
        catch (ApiRequestException e)
        {
            logger.LogError(e, "Telegram API error");
            return false;
        }
    }
}
