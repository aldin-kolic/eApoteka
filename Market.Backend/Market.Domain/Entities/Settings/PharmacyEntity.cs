using Market.Domain.Common;

namespace Market.Domain.Entities.Settings;

public sealed class PharmacyEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? WorkingHours { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int AddressMaxLength = 200;
        public const int CityMaxLength = 100;
        public const int PhoneMaxLength = 30;
        public const int EmailMaxLength = 200;
        public const int WorkingHoursMaxLength = 200;
    }
}