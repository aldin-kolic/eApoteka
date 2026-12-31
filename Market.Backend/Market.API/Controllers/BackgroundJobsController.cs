using Market.Application.Modules.BackgroundJobs;
using Market.Application.Modules.BackgroundJobs.Commands.RunDailyStockCheck;
using Market.Application.Modules.BackgroundJobs.Queries.GetStatus;
using Market.Application.Modules.BackgroundJobs.Queries.ListRuns;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>Uvid u pozadinske procese i ručno pokretanje; samo administrator.</summary>
[ApiController]
[Route("BackgroundJobs")]
[Authorize(Policy = PolicyNames.Admin)]
public class BackgroundJobsController(ISender sender) : ControllerBase
{
    [HttpGet("runs")]
    public async Task<PageResult<BackgroundJobRunDto>> ListRuns([FromQuery] ListBackgroundJobRunsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("daily-stock-check")]
    public async Task<GetDailyStockCheckStatusQueryDto> GetDailyStockCheckStatus(CancellationToken ct)
    {
        return await sender.Send(new GetDailyStockCheckStatusQuery(), ct);
    }

    [HttpPost("daily-stock-check/run")]
    public async Task<BackgroundJobRunDto> RunDailyStockCheck(CancellationToken ct)
    {
        return await sender.Send(new RunDailyStockCheckNowCommand(), ct);
    }
}
