using System.Linq.Expressions;
using Market.Domain.Entities.BackgroundJobs;

namespace Market.Application.Modules.BackgroundJobs;

/// <summary>Jedno pokretanje; isti oblik u stanju, historiji i odgovoru na ručno pokretanje.</summary>
public sealed class BackgroundJobRunDto
{
    public required int Id { get; init; }
    public required string JobName { get; init; }
    public required BackgroundJobTrigger Trigger { get; init; }
    public required BackgroundJobStatus Status { get; init; }
    public required DateTime StartedAtUtc { get; init; }

    /// <summary>Null dok proces traje.</summary>
    public required DateTime? FinishedAtUtc { get; init; }

    /// <summary>Broj napravljenih obavijesti; null dok proces traje i kad nije uspio.</summary>
    public required int? CreatedCount { get; init; }
    public required string? ErrorMessage { get; init; }

    /// <summary>Expression, a ne obična metoda: EF ga prevede u SQL i pročita samo ove kolone.</summary>
    public static readonly Expression<Func<BackgroundJobRunEntity, BackgroundJobRunDto>> Projection = x => new BackgroundJobRunDto
    {
        Id = x.Id,
        JobName = x.JobName,
        Trigger = x.Trigger,
        Status = x.Status,
        StartedAtUtc = x.StartedAtUtc,
        FinishedAtUtc = x.FinishedAtUtc,
        CreatedCount = x.CreatedCount,
        ErrorMessage = x.ErrorMessage
    };

    private static readonly Func<BackgroundJobRunEntity, BackgroundJobRunDto> Map = Projection.Compile();

    public static BackgroundJobRunDto From(BackgroundJobRunEntity run) => Map(run);
}
