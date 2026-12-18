using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database.Configurations.Settings;

public sealed class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettingsEntity>
{
    public void Configure(EntityTypeBuilder<AppSettingsEntity> builder)
    {
        builder.ToTable("AppSettings");

        builder
            .Property(x => x.ExpiryWarningDays)
            .IsRequired();

        builder
            .Property(x => x.DefaultMinStockLevel)
            .IsRequired();
    }
}
