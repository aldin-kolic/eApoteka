using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Medicines;

namespace Market.Domain.Entities.Notifications;

/// <summary>
/// Obavijest za jednog korisnika (bilo koje uloge). Gotov tekst se ne snima:
/// frontend ga sklapa iz Type i Subject, pa radi na svim jezicima.
/// </summary>
public sealed class NotificationEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity User { get; set; } = null!;

    public NotificationType Type { get; set; }

    /// <summary>Na šta se obavijest odnosi: naziv lijeka (zahtjev, lager) ili dijagnoza (terapija).</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Lijek na koji se odnosi obavijest o lageru, inače null. Dnevna provjera po njemu prepoznaje
    /// šta je već javljeno; Subject za to nije dovoljan jer se naziv lijeka može promijeniti ili ponoviti.
    /// </summary>
    public int? MedicineId { get; set; }
    public MedicineEntity? Medicine { get; set; }

    /// <summary>Serija kojoj ističe rok, inače null.</summary>
    public int? StockBatchId { get; set; }
    public StockBatchEntity? StockBatch { get; set; }

    public bool IsRead { get; set; }

    public static class Constraints
    {
        public const int SubjectMaxLength = 200;
    }
}
