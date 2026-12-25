using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Patients;

namespace Market.Domain.Entities.Therapies;

/// <summary>
/// Stalna terapija koju je doktor propisao pacijentu. Lijekovi su u stavkama (Items).
/// Datum kraja se ne snima, nego računa: StartDate + DurationDays - 1.
/// </summary>
public sealed class TherapyEntity : BaseEntity
{
    public int PatientId { get; set; }
    public PatientEntity Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public MarketUserEntity Doctor { get; set; } = null!;

    // Zahtjev iz kojeg je terapija nastala; null = propisana direktno iz kartona
    public int? TherapyRequestId { get; set; }
    public TherapyRequestEntity? TherapyRequest { get; set; }

    // Nalaz na osnovu kojeg je propisana; null = dijagnoza upisana ručno
    public int? SpecialistFindingId { get; set; }
    public SpecialistFindingEntity? SpecialistFinding { get; set; }

    public string DiagnosisCode { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public int DurationDays { get; set; }

    /// <summary>
    /// Slučajan kod koji pacijent pokazuje u apoteci kao QR. Nije Id (može se pogađati)
    /// ni JMBG ili dijagnoza (QR može pročitati svako ko ga vidi).
    /// </summary>
    public Guid QrCode { get; set; }

    public ICollection<TherapyItemEntity> Items { get; set; } = new List<TherapyItemEntity>();

    public static class Constraints
    {
        // Iste dužine kao na nalazu, jer se dijagnoza prepisuje iz njega
        public const int DiagnosisCodeMaxLength = SpecialistFindingEntity.Constraints.DiagnosisCodeMaxLength;
        public const int DiagnosisMaxLength = SpecialistFindingEntity.Constraints.DiagnosisMaxLength;

        public const int MinDurationDays = 1;
        public const int MaxDurationDays = 90;
        public const int MaxItems = 10;
    }
}
