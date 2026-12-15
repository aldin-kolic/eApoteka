using Market.Domain.Entities.Patients;

namespace Market.Infrastructure.Database.Configurations.Patients;

public sealed class SpecialistFindingConfiguration : IEntityTypeConfiguration<SpecialistFindingEntity>
{
    public void Configure(EntityTypeBuilder<SpecialistFindingEntity> builder)
    {
        builder.ToTable("SpecialistFindings");

        builder
            .Property(x => x.SpecialistName)
            .IsRequired()
            .HasMaxLength(SpecialistFindingEntity.Constraints.SpecialistNameMaxLength);

        builder
            .Property(x => x.Specialty)
            .IsRequired()
            .HasMaxLength(SpecialistFindingEntity.Constraints.SpecialtyMaxLength);

        builder
            .Property(x => x.DiagnosisCode)
            .IsRequired()
            .HasMaxLength(SpecialistFindingEntity.Constraints.DiagnosisCodeMaxLength);

        builder
            .Property(x => x.Diagnosis)
            .IsRequired()
            .HasMaxLength(SpecialistFindingEntity.Constraints.DiagnosisMaxLength);

        builder
            .Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(SpecialistFindingEntity.Constraints.DescriptionMaxLength);

        builder
            .HasOne(x => x.Patient)
            .WithMany(x => x.Findings)
            .HasForeignKey(x => x.PatientId)
            // Cascade — a finding has no meaning without its patient. Safe here: the only
            // path from Users to SpecialistFindings goes through Patients, which is Restrict.
            .OnDelete(DeleteBehavior.Cascade);
    }
}
