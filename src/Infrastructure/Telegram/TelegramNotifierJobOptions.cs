namespace Infrastructure.Telegram;

public sealed class TelegramNotifierJobOptions
{
    public const string SettingsKey = "TelegramNotifierJob";

    public int IntervalInSeconds { get; set; }

    public int BatchSize { get; set; }
}
