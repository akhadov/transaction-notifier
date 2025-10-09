using Application.Abstractions.Messaging;
using Application.Transactions.Get;

namespace Application.Transactions.GetById;

public sealed record GetTransactionQuery(Guid TransactionId) : IQuery<TransactionResponse>;
