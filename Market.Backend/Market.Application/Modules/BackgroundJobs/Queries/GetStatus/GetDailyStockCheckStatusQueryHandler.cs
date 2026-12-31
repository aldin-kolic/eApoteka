using Market.Domain.Entities.BackgroundJobs;

namespace Market.Application.Modules.BackgroundJobs.Queries.GetStatus;

public sealed class GetDailyStockCheckStatusQueryHandler(IAppDbContext db, IDailyStockCheckSchedule schedule)
    : IRequestHandler<GetDailyStockCheckStatusQuery, GetDailyStockCheckStatusQueryDto>
{
    public async Task<GetDailyStockCheckStatusQueryDto> Handle(GetDailyStockCheckStatusQuery request, CancellationToken ct)
    {
        var runs = db.BackgroundJobRuns
            .AsNoTracking()
            .Where(x => x.JobName == BackgroundJobRunEntity.JobNames.DailyStockCheck);

        return new GetDailyStockCheckStatusQueryDto
        {
            IsEnabled = schedule.IsEnabled,
            IsRunning = await runs.AnyAsync(x => x.Status == BackgroundJobStatus.Running, ct),
            LastRun = await runs
                .Where(x => x.Status != BackgroundJobStatus.Running)
                .OrderByDescending(x => x.StartedAtUtc)
                .ThenByDescending(x => x.Id)
                .Select(BackgroundJobRunDto.Projection)
                .FirstOrDefaultAsync(ct),
            NextRunAtUtc = schedule.GetNextRunAtUtc()
        };
    }
}
