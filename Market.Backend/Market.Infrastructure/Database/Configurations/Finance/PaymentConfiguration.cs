using Market.Domain.Entities.Finance;

namespace Market.Infrastructure.Database.Configurations.Finance;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder.ToTable("Payments");

        // Isti broj decimala kao kursna lista, da se sačuva tačan kurs iz trenutka uplate.
        builder
            .Property(x => x.ExchangeRate)
            .HasPrecision(ExchangeRateEntity.Constraints.RatePrecision, ExchangeRateEntity.Constraints.RateScale);

        builder
            .HasOne(x => x.Dispensing)
            .WithOne(x => x.Payment)
            .HasForeignKey<PaymentEntity>(x => x.DispensingId)
            .OnDelete(DeleteBehavior.Restrict);

        // Najviše jedna uplata po izdavanju.
        builder
            .HasIndex(x => x.DispensingId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
