using Market.Domain.Common;

namespace Market.Domain.Entities.Patients;

public sealed class SpecialistFindingEntity : BaseEntity
{
    public int PatientId { get; set; }
    public PatientEntity Patient { get; set; } = null!;
    public string SpecialistName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public DateOnly FindingDate { get; set; }
    public string DiagnosisCode { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int SpecialistNameMaxLength = 100;
        public const int SpecialtyMaxLength = 100;
        public const int DiagnosisCodeMaxLength = 7;
        public const int DiagnosisMaxLength = 200;
        public const int DescriptionMaxLength = 2000;
    }
}