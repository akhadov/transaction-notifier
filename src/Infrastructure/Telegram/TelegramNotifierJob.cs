using System.Data.Common;
using Application.Abstractions.Data;
using Dapper;
using Domain.Transactions;
using Infrastructure.MessageBroker;
using Microsoft.Extensions.Options;
using Quartz;

namespace Infrastructure.Telegram;

[DisallowConcurrentExecution]
internal sealed class TelegramNotifierJob(
    IMessageBroker messageBroker,
    IDbConnectionFactory dbConnectionFactory,
    ITelegramService telegramService,
    IOptions<TelegramNotifierJobOptions> jobOptions)
    : IJob
{
    private readonly TelegramNotifierJobOptions _jobOptions = jobOptions.Value;

    public async Task Execute(IJobExecutionContext context)
    {
        IReadOnlyList<TransactionCreatedDomainEvent> domainEvents =
            await messageBroker.ReceiveAsync<TransactionCreatedDomainEvent>(_jobOptions.BatchSize, context.CancellationToken);

        if (!domainEvents.Any())
        {
            return;
        }

        using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        foreach (TransactionCreatedDomainEvent domainEvent in domainEvents)
        {
            const string sql = "SELECT amount, sender, receiver FROM transactions WHERE id = @TransactionId";

            dynamic? transactionDetails = await connection.QueryFirstOrDefaultAsync(sql, new { domainEvent.TransactionId });

            if (transactionDetails is not null)
            {
                string notificationMessage =
                    $"New Transaction! Amount: {transactionDetails.amount}, From: {transactionDetails.sender}, To: {transactionDetails.receiver}";

                await telegramService.SendMessageAsync(notificationMessage, context.CancellationToken);
            }
        }
    }
}
