using System.Data.Common;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Dapper;
using SharedKernel;

namespace Application.OutboxMessages.Get;

internal sealed class GetOutboxMessagesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetOutboxMessagesQuery, List<OutboxMessagesResponse>>
{
    public async Task<Result<List<OutboxMessagesResponse>>> Handle(GetOutboxMessagesQuery query, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 id AS {nameof(OutboxMessagesResponse.Id)},
                 type AS {nameof(OutboxMessagesResponse.Type)},    
                 content AS {nameof(OutboxMessagesResponse.Content)},    
                 processed_on_utc AS {nameof(OutboxMessagesResponse.ProcessedOnUtc)},
                 error AS {nameof(OutboxMessagesResponse.Error)}
             FROM outbox_messages
             """;

        List<OutboxMessagesResponse> messages = (await connection.QueryAsync<OutboxMessagesResponse>(sql, query)).AsList();

        return messages;
    }
}
