using Market.Application.Abstractions;
using Market.Domain.Entities.BackgroundJobs;
using Market.Domain.Entities.Dispensings;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Therapies;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();
    public DbSet<MedicineEntity> Medicines => Set<MedicineEntity>();
    public DbSet<PatientEntity> Patients => Set<PatientEntity>();
    public DbSet<SpecialistFindingEntity> SpecialistFindings => Set<SpecialistFindingEntity>();
    public DbSet<StockBatchEntity> StockBatches => Set<StockBatchEntity>();
    public DbSet<PharmacyEntity> Pharmacies => Set<PharmacyEntity>();
    public DbSet<AppSettingsEntity> AppSettings => Set<AppSettingsEntity>();
    public DbSet<TherapyRequestEntity> TherapyRequests => Set<TherapyRequestEntity>();
    public DbSet<TherapyEntity> Therapies => Set<TherapyEntity>();
    public DbSet<TherapyItemEntity> TherapyItems => Set<TherapyItemEntity>();
    public DbSet<DispensingEntity> Dispensings => Set<DispensingEntity>();
    public DbSet<DispensingItemEntity> DispensingItems => Set<DispensingItemEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    public DbSet<RefundEntity> Refunds => Set<RefundEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();
    public DbSet<BackgroundJobRunEntity> BackgroundJobRuns => Set<BackgroundJobRunEntity>();

    private readonly TimeProvider _clock;

    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}