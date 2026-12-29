using Market.Domain.Entities.Finance;

namespace Market.Infrastructure.Database.Configurations.Finance;

public sealed class RefundConfiguration : IEntityTypeConfiguration<RefundEntity>
{
    public void Configure(EntityTypeBuilder<RefundEntity> builder)
    {
        builder.ToTable("Refunds");

        builder
            .Property(x => x.ExchangeRate)
            .HasPrecision(ExchangeRateEntity.Constraints.RatePrecision, ExchangeRateEntity.Constraints.RateScale);

        builder
            .HasOne(x => x.Payment)
            .WithOne(x => x.Refund)
            .HasForeignKey<RefundEntity>(x => x.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Uplata se može vratiti samo jednom.
        builder
            .HasIndex(x => x.PaymentId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
