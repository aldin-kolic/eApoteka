using Market.Domain.Entities.Therapies;

namespace Market.Infrastructure.Database.Configurations.Therapies;

public sealed class TherapyItemConfiguration : IEntityTypeConfiguration<TherapyItemEntity>
{
    public void Configure(EntityTypeBuilder<TherapyItemEntity> builder)
    {
        builder.ToTable("TherapyItems");

        builder
            .Property(x => x.Dosage)
            .IsRequired()
            .HasMaxLength(TherapyItemEntity.Constraints.DosageMaxLength);

        builder
            .Property(x => x.Instructions)
            .HasMaxLength(TherapyItemEntity.Constraints.InstructionsMaxLength);

        builder
            .HasOne(x => x.Therapy)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.TherapyId)
            // Stavka ne postoji bez svoje terapije.
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Medicine)
            .WithMany()
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
