using Market.Domain.Entities.BackgroundJobs;

namespace Market.Application.Modules.BackgroundJobs.Queries.ListRuns;

/// <summary>Historija pokretanja, najnovije prvo.</summary>
public sealed class ListBackgroundJobRunsQuery : BasePagedQuery<BackgroundJobRunDto>
{
    /// <summary>Null = svi statusi.</summary>
    public BackgroundJobStatus? Status { get; init; }
}
