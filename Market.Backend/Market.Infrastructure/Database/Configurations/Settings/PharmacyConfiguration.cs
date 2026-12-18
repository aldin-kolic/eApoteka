using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database.Configurations.Settings;

public sealed class PharmacyConfiguration : IEntityTypeConfiguration<PharmacyEntity>
{
    public void Configure(EntityTypeBuilder<PharmacyEntity> builder)
    {
        builder.ToTable("Pharmacies");
        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(PharmacyEntity.Constraints.NameMaxLength);
        
        builder
            .Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(PharmacyEntity.Constraints.AddressMaxLength);
        builder
            .Property(x => x.City)
            .IsRequired()
            .HasMaxLength(PharmacyEntity.Constraints.CityMaxLength);
        builder
            .Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(PharmacyEntity.Constraints.PhoneMaxLength);
        builder
            .Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(PharmacyEntity.Constraints.EmailMaxLength);
        builder
            .Property(x => x.WorkingHours)
            .HasMaxLength(PharmacyEntity.Constraints.WorkingHoursMaxLength);
    }
}