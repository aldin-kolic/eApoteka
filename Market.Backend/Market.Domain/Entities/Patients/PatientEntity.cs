using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Patients;

public sealed class PatientEntity : BaseEntity
{
    public string Jmbg { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public int DoctorId { get; set; }
    public MarketUserEntity Doctor { get; set; } = null!;
    public int? UserId { get; set; }
    public MarketUserEntity? User { get; set; }
    public ICollection<SpecialistFindingEntity> Findings { get; set; } = new List<SpecialistFindingEntity>();
    
    public static class Constraints
    {
        public const int JmbgLength = 13;
        public const int FirstNameMaxLength = 100;
        public const int LastNameMaxLength = 100;
        public const int PhoneMaxLength = 20;
        public const int AddressMaxLength = 100;
        public const int CityMaxLength = 50;
    }
}