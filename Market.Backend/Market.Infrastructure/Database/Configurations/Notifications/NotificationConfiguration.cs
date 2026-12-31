using Market.Domain.Entities.Notifications;

namespace Market.Infrastructure.Database.Configurations.Notifications;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("Notifications");

        builder
            .Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.SubjectMaxLength);

        // Broj nepročitanih se čita često (zvonce u headeru)
        builder
            .HasIndex(x => new { x.UserId, x.IsRead });

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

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
    }
}
