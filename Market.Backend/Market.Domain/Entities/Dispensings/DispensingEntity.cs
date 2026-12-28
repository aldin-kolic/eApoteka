using Market.Domain.Common;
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

    public ICollection<DispensingItemEntity> Items { get; set; } = new List<DispensingItemEntity>();
}
