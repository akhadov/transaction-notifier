using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Transactions.Create;

internal sealed class CreateTransactionCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateTransactionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = command.Amount,
            Sender = command.Sender,
            Receiver = command.Receiver,
            CreatedAt = dateTimeProvider.UtcNow
        };

        transaction.Raise(new TransactionCreatedDomainEvent(transaction.Id));

        context.Transactions.Add(transaction);

        await context.SaveChangesAsync(cancellationToken);

        return transaction.Id;
    }
}
