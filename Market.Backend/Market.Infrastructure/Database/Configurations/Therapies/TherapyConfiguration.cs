using Market.Domain.Entities.Therapies;

namespace Market.Infrastructure.Database.Configurations.Therapies;

public sealed class TherapyConfiguration : IEntityTypeConfiguration<TherapyEntity>
{
    public void Configure(EntityTypeBuilder<TherapyEntity> builder)
    {
        builder.ToTable("Therapies");

        builder
            .Property(x => x.DiagnosisCode)
            .IsRequired()
            .HasMaxLength(TherapyEntity.Constraints.DiagnosisCodeMaxLength);

        builder
            .Property(x => x.Diagnosis)
            .IsRequired()
            .HasMaxLength(TherapyEntity.Constraints.DiagnosisMaxLength);

        // Jedan zahtjev -> najviše jedna terapija. NULL (terapija bez zahtjeva) se smije ponavljati.
        builder
            .HasIndex(x => x.TherapyRequestId)
            .IsUnique()
            .HasFilter("[TherapyRequestId] IS NOT NULL AND [IsDeleted] = 0");

        // Bez filtera na IsDeleted: ni kod obrisane terapije se ne smije ponoviti
        builder
            .HasIndex(x => x.QrCode)
            .IsUnique();

        builder
            .HasOne(x => x.Patient)
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Doctor)
            .WithMany()
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.TherapyRequest)
            .WithOne()
            .HasForeignKey<TherapyEntity>(x => x.TherapyRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.SpecialistFinding)
            .WithMany()
            .HasForeignKey(x => x.SpecialistFindingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
