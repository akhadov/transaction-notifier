using System.Data.Common;
using System.Globalization;
using System.Text;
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
            await messageBroker.ReceiveAsync<TransactionCreatedDomainEvent>(
                _jobOptions.BatchSize,
                context.CancellationToken);

        if (domainEvents.Count == 0)
        {
            return;
        }

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql = """
                           SELECT amount,
                                  sender,
                                  receiver
                           FROM transactions
                           WHERE id = @TransactionId
                           """;

        foreach (TransactionCreatedDomainEvent domainEvent in domainEvents)
        {
            TransactionDetails? transactionDetails =
                await connection.QueryFirstOrDefaultAsync<TransactionDetails>(sql, new { domainEvent.TransactionId });

            if (transactionDetails is null)
            {
                continue;
            }

            var sb = new StringBuilder();


            sb.AppendLine("💸 New Transaction Alert!");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine(CultureInfo.InvariantCulture, $"💰 Amount: {transactionDetails.Amount}");
            sb.AppendLine(CultureInfo.InvariantCulture, $"👤 From: {transactionDetails.Sender}");
            sb.AppendLine(CultureInfo.InvariantCulture, $"🏦 To: {transactionDetails.Receiver}");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("✅ Status: Successful");

            string notificationMessage = sb.ToString();

            await telegramService.SendMessageAsync(notificationMessage, context.CancellationToken);
        }
    }

    private sealed record TransactionDetails(decimal Amount, string Sender, string Receiver);
}
