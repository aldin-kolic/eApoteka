using Market.Domain.Entities.Dispensings;

namespace Market.Infrastructure.Database.Configurations.Dispensings;

public sealed class DispensingItemConfiguration : IEntityTypeConfiguration<DispensingItemEntity>
{
    public void Configure(EntityTypeBuilder<DispensingItemEntity> builder)
    {
        builder.ToTable("DispensingItems");

        builder
            .HasOne(x => x.Dispensing)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.DispensingId)
            // Stavka ne postoji bez svog izdavanja.
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Medicine)
            .WithMany()
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.StockBatch)
            .WithMany()
            .HasForeignKey(x => x.StockBatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.TherapyItem)
            .WithMany()
            .HasForeignKey(x => x.TherapyItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
