using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Transactions.Delete;

internal sealed class DeleteTransactionCommandHandler(IApplicationDbContext context) : ICommandHandler<DeleteTransactionCommand>
{
    public async Task<Result> Handle(DeleteTransactionCommand command, CancellationToken cancellationToken)
    {
        Transaction? transaction = await context.Transactions
            .SingleOrDefaultAsync(t => t.Id == command.TransactionId, cancellationToken);

        if (transaction is null)
        {
            return Result.Failure(TransactionErrors.NotFound(command.TransactionId));
        }

        context.Transactions.Remove(transaction);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
