using SharedKernel;

namespace Domain.Transactions;

public sealed record TransactionCreatedDomainEvent(Guid TransactionId) : IDomainEvent;
