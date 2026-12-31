using Market.Domain.Entities.BackgroundJobs;

namespace Market.Application.Modules.BackgroundJobs.Commands.RunDailyStockCheck;

public sealed class RunDailyStockCheckNowCommandHandler(IDailyStockCheckRunner runner)
    : IRequestHandler<RunDailyStockCheckNowCommand, BackgroundJobRunDto>
{
    public async Task<BackgroundJobRunDto> Handle(RunDailyStockCheckNowCommand request, CancellationToken ct)
    {
        var run = await runner.RunAsync(BackgroundJobTrigger.Manual)
            ?? throw new MarketConflictException("Provjera zaliha već radi. Sačekajte da završi.");

        return BackgroundJobRunDto.From(run);
    }
}
