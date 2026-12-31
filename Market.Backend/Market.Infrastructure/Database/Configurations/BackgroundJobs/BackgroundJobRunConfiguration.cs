using Market.Domain.Entities.BackgroundJobs;

namespace Market.Infrastructure.Database.Configurations.BackgroundJobs;

public sealed class BackgroundJobRunConfiguration : IEntityTypeConfiguration<BackgroundJobRunEntity>
{
    /// <summary>Po ovom nazivu se greška "proces već radi" razlikuje od ostalih grešaka baze.</summary>
    public const string SingleRunningIndexName = "IX_BackgroundJobRuns_JobName_Running";

    public void Configure(EntityTypeBuilder<BackgroundJobRunEntity> builder)
    {
        builder.ToTable("BackgroundJobRuns");

        builder
            .Property(x => x.JobName)
            .IsRequired()
            .HasMaxLength(BackgroundJobRunEntity.Constraints.JobNameMaxLength);

        builder
            .Property(x => x.ErrorMessage)
            .HasMaxLength(BackgroundJobRunEntity.Constraints.ErrorMessageMaxLength);

        // Najviše jedan red "u toku" po procesu (Status 1 = Running); završenih može biti koliko god.
        builder
            .HasIndex(x => x.JobName)
            .IsUnique()
            .HasFilter("[Status] = 1 AND [IsDeleted] = 0")
            .HasDatabaseName(SingleRunningIndexName);
    }
}
