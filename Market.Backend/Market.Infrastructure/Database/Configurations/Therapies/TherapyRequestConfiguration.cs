using Market.Domain.Entities.Therapies;

namespace Market.Infrastructure.Database.Configurations.Therapies;

public sealed class TherapyRequestConfiguration : IEntityTypeConfiguration<TherapyRequestEntity>
{
    public void Configure(EntityTypeBuilder<TherapyRequestEntity> builder)
    {
        builder.ToTable("TherapyRequests");

        builder
            .Property(x => x.Note)
            .IsRequired()
            .HasMaxLength(TherapyRequestEntity.Constraints.NoteMaxLength);

        builder
            .Property(x => x.DoctorComment)
            .HasMaxLength(TherapyRequestEntity.Constraints.DoctorCommentMaxLength);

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
            .HasOne(x => x.Medicine)
            .WithMany()
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}