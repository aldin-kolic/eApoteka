using Market.Domain.Entities.BackgroundJobs;
using Market.Domain.Entities.Dispensings;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Therapies;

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
    DbSet<PatientEntity> Patients { get; }
    DbSet<SpecialistFindingEntity> SpecialistFindings { get; }
    DbSet<StockBatchEntity> StockBatches { get; }
    DbSet<PharmacyEntity> Pharmacies { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }
    DbSet<TherapyRequestEntity> TherapyRequests { get; }
    DbSet<TherapyEntity> Therapies { get; }
    DbSet<TherapyItemEntity> TherapyItems { get; }
    DbSet<DispensingEntity> Dispensings { get; }
    DbSet<DispensingItemEntity> DispensingItems { get; }
    DbSet<PaymentEntity> Payments { get; }
    DbSet<RefundEntity> Refunds { get; }
    DbSet<NotificationEntity> Notifications { get; }
    DbSet<BackgroundJobRunEntity> BackgroundJobRuns { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}