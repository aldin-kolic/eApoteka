using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Patients;

namespace Market.Domain.Entities.Therapies;

public sealed class TherapyRequestEntity : BaseEntity
{
    public int PatientId { get; set; }
    public PatientEntity Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public MarketUserEntity Doctor { get; set; } = null!;
    public int MedicineId { get; set; }
    public MedicineEntity Medicine { get; set; } = null!;
    public string Note { get; set; } = string.Empty;
    public TherapyRequestStatus Status { get; set; } = TherapyRequestStatus.Pending;
    public string? DoctorComment { get; set; }

    public static class Constraints
    {
        public const int NoteMaxLength = 1000;
        public const int DoctorCommentMaxLength = 1000;
    }
}