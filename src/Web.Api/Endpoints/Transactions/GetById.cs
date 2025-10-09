using Application.Abstractions.Messaging;
using Application.Transactions.Get;
using Application.Transactions.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Transactions;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("transactions/{transactionId:guid}", async (
            Guid transactionId,
            IQueryHandler<GetTransactionQuery, TransactionResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<TransactionResponse> result = await handler.Handle(new GetTransactionQuery(transactionId), cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Transactions);
    }
}
