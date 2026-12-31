using Market.Domain.Common;

namespace Market.Domain.Entities.BackgroundJobs;

/// <summary>
/// Jedno pokretanje pozadinskog procesa. Red nastaje na početku (Running) i dopuni se na kraju.
/// Baza dozvoljava najviše jedan Running red po procesu, pa taj red služi i kao brava.
/// </summary>
public sealed class BackgroundJobRunEntity : BaseEntity
{
    public string JobName { get; set; } = string.Empty;

    public BackgroundJobTrigger Trigger { get; set; }

    public BackgroundJobStatus Status { get; set; }

    public DateTime StartedAtUtc { get; set; }

    /// <summary>Null dok proces traje.</summary>
    public DateTime? FinishedAtUtc { get; set; }

    /// <summary>Broj napravljenih obavijesti; null dok proces traje i kad nije uspio.</summary>
    public int? CreatedCount { get; set; }

    /// <summary>Kratka poruka za administratora. Puni detalji greške su samo u logu.</summary>
    public string? ErrorMessage { get; set; }

    public static class JobNames
    {
        public const string DailyStockCheck = "DailyStockCheck";
    }

    public static class Constraints
    {
        public const int JobNameMaxLength = 100;
        public const int ErrorMessageMaxLength = 500;
    }
}
