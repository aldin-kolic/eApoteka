namespace Market.Application.Modules.BackgroundJobs.Queries.GetStatus;

public sealed class GetDailyStockCheckStatusQueryDto
{
    /// <summary>Da li se provjera pokreće automatski.</summary>
    public required bool IsEnabled { get; init; }
    public required bool IsRunning { get; init; }

    /// <summary>Posljednje završeno pokretanje; null ako nijedno još nije završilo.</summary>
    public required BackgroundJobRunDto? LastRun { get; init; }

    /// <summary>Null kad je automatsko pokretanje isključeno.</summary>
    public required DateTime? NextRunAtUtc { get; init; }
}
