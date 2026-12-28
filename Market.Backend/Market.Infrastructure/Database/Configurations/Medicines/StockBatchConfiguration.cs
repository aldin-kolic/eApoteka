using Market.Domain.Entities.Medicines;

namespace Market.Infrastructure.Database.Configurations.Medicines;

public sealed class StockBatchConfiguration : IEntityTypeConfiguration<StockBatchEntity>
{
    public void Configure(EntityTypeBuilder<StockBatchEntity> builder)
    {
        builder.ToTable("StockBatches");

        builder
            .Property(x => x.BatchNumber)
            .IsRequired()
            .HasMaxLength(StockBatchEntity.Constraints.BatchNumberMaxLength);

        builder
            .Property(x => x.RowVersion)
            .IsRowVersion();

        builder
            .HasOne(x => x.Medicine)
            .WithMany(x => x.StockBatches)
            .HasForeignKey(x => x.MedicineId)
            // Restrict — a batch is real stock on the shelf (and later has dispensings),
            // so the database rejects a hard DELETE of a medicine that still has batches.
            .OnDelete(DeleteBehavior.Restrict);
    }
}
