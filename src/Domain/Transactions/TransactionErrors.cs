using SharedKernel;

namespace Domain.Transactions;

public static class TransactionErrors
{
    public static Error AlreadySent(Guid transactionId) => Error.Problem(
        "Transaction.AlreadySent",
        $"Transaction with Id '{transactionId}' is already sent.");

    public static Error NotFound(Guid transactionId) => Error.NotFound(
        "Transaction.NotFound",
        $"Transaction with Id '{transactionId}' was not found.");
}
