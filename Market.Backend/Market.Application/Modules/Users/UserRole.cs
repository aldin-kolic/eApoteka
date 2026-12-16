namespace Market.Application.Modules.Users;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Admin,
    Doctor,
    Pharmacist,
    Patient
}

public static class UserRoleExtensions
{
    public static UserRole GetRole(this MarketUserEntity user)
    {
        if (user.IsAdmin) return UserRole.Admin;
        
        if (user.IsDoctor) return UserRole.Doctor;
        
        if (user.IsPharmacist) return UserRole.Pharmacist;
        
        if (user.IsPatient) return UserRole.Patient;

        return UserRole.Patient;
    }
}