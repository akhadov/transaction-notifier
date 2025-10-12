namespace Infrastructure.MessageBroker;

public sealed class MessageBrokerSettings
{
    public const string SettingsKey = "MessageBroker";

    public string HostName { get; init; }

    public int Port { get; init; }

    public string UserName { get; init; }

    public string Password { get; init; }

    public string QueueName { get; init; }
}