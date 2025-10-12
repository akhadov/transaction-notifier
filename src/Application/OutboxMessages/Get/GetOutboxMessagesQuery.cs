using Application.Abstractions.Messaging;

namespace Application.OutboxMessages.Get;

public sealed record GetOutboxMessagesQuery : IQuery<List<OutboxMessagesResponse>>;
