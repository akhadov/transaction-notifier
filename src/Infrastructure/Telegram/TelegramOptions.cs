namespace Infrastructure.Telegram;

public sealed class TelegramOptions
{
    public const string SettingsKey = "Telegram";

    public string BotToken { get; set; }

    public string ChatId { get; set; }
}
