using Application.Abstractions.Messaging;
using Application.OutboxMessages.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.OutboxMessages;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("outbox-messages", async (
            IQueryHandler<GetOutboxMessagesQuery, List<OutboxMessagesResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<List<OutboxMessagesResponse>> result = await handler.Handle(new GetOutboxMessagesQuery(), cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.OutboxMessages);
    }
}
