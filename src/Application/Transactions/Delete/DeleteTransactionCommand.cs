using Application.Abstractions.Messaging;

namespace Application.Transactions.Delete;

public sealed record DeleteTransactionCommand(Guid TransactionId) : ICommand;
