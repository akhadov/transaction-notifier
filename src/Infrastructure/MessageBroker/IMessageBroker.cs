using SharedKernel;

namespace Infrastructure.MessageBroker;

public interface IMessageBroker
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : IDomainEvent;

    Task<IReadOnlyList<T>> ReceiveAsync<T>(int batchSize, CancellationToken cancellationToken = default) where T : IDomainEvent;
}
