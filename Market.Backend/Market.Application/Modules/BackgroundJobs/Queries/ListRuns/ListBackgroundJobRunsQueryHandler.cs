namespace Market.Application.Modules.BackgroundJobs.Queries.ListRuns;

public sealed class ListBackgroundJobRunsQueryHandler(IAppDbContext db)
    : IRequestHandler<ListBackgroundJobRunsQuery, PageResult<BackgroundJobRunDto>>
{
    public async Task<PageResult<BackgroundJobRunDto>> Handle(ListBackgroundJobRunsQuery request, CancellationToken ct)
    {
        var q = db.BackgroundJobRuns.AsNoTracking();

        if (request.Status.HasValue)
            q = q.Where(x => x.Status == request.Status.Value);

        var projectedQuery = q
            .OrderByDescending(x => x.StartedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(BackgroundJobRunDto.Projection);

        return await PageResult<BackgroundJobRunDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
