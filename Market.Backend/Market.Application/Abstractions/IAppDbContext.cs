using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }
    DbSet<MedicineEntity> Medicines { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}