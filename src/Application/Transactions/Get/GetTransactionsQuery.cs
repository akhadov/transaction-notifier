using Application.Abstractions.Messaging;

namespace Application.Transactions.Get;

public sealed record GetTransactionsQuery : IQuery<List<TransactionResponse>>;
