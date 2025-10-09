using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Transactions.Get;

internal class GetTransactionsQueryHandler(
    IApplicationDbContext context) : IQueryHandler<GetTransactionsQuery, List<TransactionResponse>>
{
    public async Task<Result<List<TransactionResponse>>> Handle(GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        List<TransactionResponse> transactions = await context.Transactions
            .Select(transaction => new TransactionResponse
            {
                TransactionId = transaction.Id,
                Amount = transaction.Amount,
                Sender = transaction.Sender,
                Receiver = transaction.Receiver,
                CreatedAt = transaction.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return transactions;
    }
}
