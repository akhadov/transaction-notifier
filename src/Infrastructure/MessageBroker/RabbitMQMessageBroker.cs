using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using SharedKernel;

namespace Infrastructure.MessageBroker;

internal sealed class RabbitMQMessageBroker : IMessageBroker, IAsyncDisposable
{
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All
    };

    private readonly MessageBrokerSettings _messageBrokerSettings;
    private readonly IConnection _connection;

    public RabbitMQMessageBroker(IOptions<MessageBrokerSettings> messageBrokerSettings)
    {
        _messageBrokerSettings = messageBrokerSettings.Value;

        var factory = new ConnectionFactory
        {
            HostName = _messageBrokerSettings.HostName,
            Port = _messageBrokerSettings.Port,
            UserName = _messageBrokerSettings.UserName,
            Password = _messageBrokerSettings.Password
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
        where T : IDomainEvent
    {
        IChannel channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        try
        {
            await channel.QueueDeclareAsync(
                queue: _messageBrokerSettings.QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            string payload = JsonConvert.SerializeObject(message, JsonSettings);
            byte[] body = Encoding.UTF8.GetBytes(payload);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _messageBrokerSettings.QueueName,
                body: body,
                cancellationToken: cancellationToken);
        }
        finally
        {
            await channel.CloseAsync(cancellationToken);
            await channel.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<T>> ReceiveAsync<T>(int batchSize, CancellationToken cancellationToken = default)
        where T : IDomainEvent
    {
        IChannel channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        try
        {
            await channel.QueueDeclareAsync(
                queue: _messageBrokerSettings.QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            var messages = new List<T>();

            for (int i = 0; i < batchSize; i++)
            {
                BasicGetResult? result = await channel.BasicGetAsync(
                    _messageBrokerSettings.QueueName,
                    autoAck: true,
                    cancellationToken);

                if (result is null)
                {
                    break;
                }

                string messagePayload = Encoding.UTF8.GetString(result.Body.ToArray());
                T? domainEvent = JsonConvert.DeserializeObject<T>(messagePayload, JsonSettings);

                if (domainEvent is null)
                {
                    continue;
                }

                messages.Add(domainEvent);
            }

            return messages;
        }
        finally
        {
            await channel.CloseAsync(cancellationToken);
            await channel.DisposeAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.CloseAsync();
        await _connection.DisposeAsync();
    }
}
