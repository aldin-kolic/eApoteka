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

        // UPDATE provjerava i stari status (WHERE Status = ...): od dva istovremena storna prođe samo jedan,
        // pa se kutije i novac ne mogu vratiti dvaput.
        builder
            .Property(x => x.Status)
            .IsConcurrencyToken();

        builder
            .Property(x => x.CancellationReason)
            .HasMaxLength(DispensingEntity.Constraints.CancellationReasonMaxLength);

        builder
            .HasOne(x => x.CancelledBy)
            .WithMany()
            .HasForeignKey(x => x.CancelledById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
