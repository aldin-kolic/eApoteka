using Market.Domain.Entities.Dispensings;

namespace Market.Infrastructure.Database.Configurations.Dispensings;

public sealed class DispensingConfiguration : IEntityTypeConfiguration<DispensingEntity>
{
    public void Configure(EntityTypeBuilder<DispensingEntity> builder)
    {
        builder.ToTable("Dispensings");

        builder
            .HasOne(x => x.Patient)
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Pharmacist)
            .WithMany()
            .HasForeignKey(x => x.PharmacistId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Therapy)
            .WithMany()
            .HasForeignKey(x => x.TherapyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
