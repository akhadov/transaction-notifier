using Microsoft.Extensions.Options;
using Quartz;

namespace Infrastructure.Telegram;

internal sealed class TelegramNotifierJobSetup : IConfigureOptions<QuartzOptions>
{
    private readonly TelegramNotifierJobOptions _jobOptions;

    public TelegramNotifierJobSetup(IOptions<TelegramNotifierJobOptions> jobOptions)
    {
        _jobOptions = jobOptions.Value;
    }

    public void Configure(QuartzOptions options)
    {
        const string jobName = nameof(TelegramNotifierJob);

        options
            .AddJob<TelegramNotifierJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_jobOptions.IntervalInSeconds).RepeatForever()));
    }
}