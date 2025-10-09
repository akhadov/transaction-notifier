using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Transactions.Get;
using Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Transactions.GetById;

internal class GetTransactionQueryHandler(
    IApplicationDbContext context) : IQueryHandler<GetTransactionQuery, TransactionResponse>
{
    public async Task<Result<TransactionResponse>> Handle(GetTransactionQuery query, CancellationToken cancellationToken)
    {
        TransactionResponse? transaction = await context.Transactions
            .Where(t => t.Id == query.TransactionId)
            .Select(transaction => new TransactionResponse
            {
                TransactionId = transaction.Id,
                Amount = transaction.Amount,
                Sender = transaction.Sender,
                Receiver = transaction.Receiver,
                CreatedAt = transaction.CreatedAt
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (transaction is null)
        {
            return Result.Failure<TransactionResponse>(TransactionErrors.NotFound(query.TransactionId));
        }

        return transaction;
    }
}
