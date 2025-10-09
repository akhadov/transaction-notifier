using Application.Abstractions.Messaging;
using Application.Transactions.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Transactions;

internal sealed class Create : IEndpoint
{
    public sealed class Request
    {
        public decimal Amount { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("transactions", async (
            Request request,
            ICommandHandler<CreateTransactionCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateTransactionCommand
            {
                Amount = request.Amount,
                Sender = request.Sender,
                Receiver = request.Receiver
            };

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Transactions);
    }
}
