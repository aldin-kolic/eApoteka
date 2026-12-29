using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Therapies;

namespace Market.Domain.Entities.Dispensings;

/// <summary>
/// Jedno izdavanje lijekova pacijentu u apoteci. Izdati lijekovi su u stavkama (Items), a vrijeme je CreatedAtUtc.
/// </summary>
public sealed class DispensingEntity : BaseEntity
{
    public int PatientId { get; set; }
    public PatientEntity Patient { get; set; } = null!;

    public int PharmacistId { get; set; }
    public MarketUserEntity Pharmacist { get; set; } = null!;

    // null = izdati su samo lijekovi van liste, na recept
    public int? TherapyId { get; set; }
    public TherapyEntity? Therapy { get; set; }

    public DispensingStatus Status { get; set; } = DispensingStatus.Completed;

    /// <summary>Zbir punih cijena svih stavki, u KM.</summary>
    public decimal TotalFullPrice { get; set; }

    /// <summary>Koliko pacijent plaća za cijelo izdavanje, u KM.</summary>
    public decimal TotalToPay { get; set; }

    public ICollection<DispensingItemEntity> Items { get; set; } = new List<DispensingItemEntity>();

    // null = izdavanje od 0 KM, bez uplate
    public PaymentEntity? Payment { get; set; }

    // Podaci o stornu su ovdje, a ne na povratu novca, jer storno izdavanja od 0 KM nema povrat.
    // Popunjeni su samo kad je Status = Cancelled.

    public DateTime? CancelledAtUtc { get; set; }

    public int? CancelledById { get; set; }
    public MarketUserEntity? CancelledBy { get; set; }

    public string? CancellationReason { get; set; }

    public static class Constraints
    {
        public const int CancellationReasonMaxLength = 500;
    }
}
