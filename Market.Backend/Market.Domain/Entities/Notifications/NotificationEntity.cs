using Market.Domain.Common;
using Market.Domain.Entities.Identity;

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

    /// <summary>Na šta se obavijest odnosi: naziv lijeka (zahtjev) ili dijagnoza (terapija).</summary>
    public string Subject { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public static class Constraints
    {
        public const int SubjectMaxLength = 200;
    }
}
