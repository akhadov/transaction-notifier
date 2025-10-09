using Application.Abstractions.Messaging;
using Application.Transactions.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Transactions;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("transactions", async (
            IQueryHandler<GetTransactionsQuery, List<TransactionResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<List<TransactionResponse>> result = await handler.Handle(new GetTransactionsQuery(), cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Transactions);
    }
}
