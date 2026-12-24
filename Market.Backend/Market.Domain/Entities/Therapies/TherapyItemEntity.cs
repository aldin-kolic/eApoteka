using Market.Domain.Common;
using Market.Domain.Entities.Medicines;

namespace Market.Domain.Entities.Therapies;

/// <summary>
/// Jedan lijek u terapiji, s doziranjem.
/// </summary>
public sealed class TherapyItemEntity : BaseEntity
{
    public int TherapyId { get; set; }
    public TherapyEntity Therapy { get; set; } = null!;

    public int MedicineId { get; set; }
    public MedicineEntity Medicine { get; set; } = null!;

    // "ujutro-podne-naveče", npr. "1-0-1"; pravila su u klasi Dosage
    public string Dosage { get; set; } = string.Empty;

    // Napomena uz lijek, npr. "poslije jela"
    public string? Instructions { get; set; }

    public static class Constraints
    {
        public const int DosageMaxLength = 5;
        public const int InstructionsMaxLength = 500;
    }
}
