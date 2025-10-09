using SharedKernel;

namespace Domain.Transactions;

public sealed record TransactionSentDomainEvent(Guid TransactionId) : IDomainEvent;
