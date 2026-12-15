using Market.Domain.Entities.Patients;

namespace Market.Infrastructure.Database.Configurations.Patients;

public sealed class PatientConfiguration : IEntityTypeConfiguration<PatientEntity>
{
    public void Configure(EntityTypeBuilder<PatientEntity> builder)
    {
        builder.ToTable("Patients");
        
        builder
            .Property(x => x.Jmbg)
            .IsRequired()
            .HasMaxLength(PatientEntity.Constraints.JmbgLength)
            .IsFixedLength();
        
        builder
            .Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(PatientEntity.Constraints.FirstNameMaxLength);
        
        builder
            .Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(PatientEntity.Constraints.LastNameMaxLength);
        
        builder
            .Property(x => x.Phone)
            .HasMaxLength(PatientEntity.Constraints.PhoneMaxLength);    
        
        builder
            .Property(x => x.Address)
            .HasMaxLength(PatientEntity.Constraints.AddressMaxLength);
        
        builder
            .Property(x => x.City)
            .HasMaxLength(PatientEntity.Constraints.CityMaxLength);
        
        builder.HasIndex(x => x.Jmbg)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Doctor)
            .WithMany()
            .HasForeignKey(x => x.DoctorId)
            // Restrict — the database rejects a hard DELETE of a doctor that has patients.
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<PatientEntity>(x => x.UserId)
            // Restrict — the database rejects a hard DELETE of a user that has a patient profile.
            .OnDelete(DeleteBehavior.Restrict);
    }
}