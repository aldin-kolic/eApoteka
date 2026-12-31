using Market.Application.Abstractions;
using Market.Shared.Options;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.BackgroundJobs;

public sealed class DailyStockCheckSchedule(IOptions<DailyStockCheckOptions> options, TimeProvider timeProvider)
    : IDailyStockCheckSchedule
{
    public bool IsEnabled => options.Value.Enabled;

    public DateTime? GetNextRunAtUtc()
    {
        if (!IsEnabled)
            return null;

        var nextRun = DailySchedule.GetNextRun(timeProvider.GetLocalNow().DateTime, options.Value.GetRunAt());

        return DailySchedule.ToUtc(nextRun, timeProvider.LocalTimeZone);
    }
}
