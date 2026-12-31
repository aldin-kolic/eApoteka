using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Stock.Commands.RunDailyCheck;
using Market.Domain.Entities.BackgroundJobs;
using Market.Infrastructure.Database.Configurations.BackgroundJobs;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Market.Infrastructure.BackgroundJobs;

/// <summary>
/// Singleton: pamti kada je aplikacija startala i završetak koji se nije uspio snimiti.
/// Računa na to da radi jedna instanca aplikacije; druga bi pri startu zatvorila redove prve.
/// </summary>
public sealed class DailyStockCheckRunner(
    IServiceScopeFactory scopeFactory,
    IHostApplicationLifetime lifetime,
    TimeProvider timeProvider,
    ILogger<DailyStockCheckRunner> logger) : IDailyStockCheckRunner
{
    public const string InterruptedMessage = "Prekinuto gašenjem aplikacije.";
    public const string UnexpectedErrorMessage = "Neočekivana greška. Detalji su u logu aplikacije.";

    private const string JobName = BackgroundJobRunEntity.JobNames.DailyStockCheck;

    private readonly DateTime _appStartedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

    private BackgroundJobRunEntity? _unsavedRun;

    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    public async Task<BackgroundJobRunEntity?> RunAsync(BackgroundJobTrigger trigger)
    {
        await CloseStaleRunsAsync();

        // Evidencija ima svoj DbContext. Da ga dijeli s provjerom, snimanje greške bi snimilo i
        // obavijesti koje je neuspjela provjera ostavila nedovršene.
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        var run = await TryStartAsync(db, trigger);

        if (run is null)
            return null;

        await ExecuteAsync(run);
        await SaveFinishedAsync(db, run);

        return run;
    }

    public async Task CloseStaleRunsAsync()
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        var unsavedRun = _unsavedRun;

        if (unsavedRun is not null)
            db.BackgroundJobRuns.Update(unsavedRun);

        // Samo redovi stariji od ove aplikacije: noviji pripada provjeri koja možda upravo radi
        var interrupted = await db.BackgroundJobRuns
            .Where(x => x.JobName == JobName
                && x.Status == BackgroundJobStatus.Running
                && x.StartedAtUtc < _appStartedAtUtc)
            .ToListAsync();

        foreach (var run in interrupted)
        {
            Finish(run, BackgroundJobStatus.Failed, errorMessage: InterruptedMessage);
            logger.LogWarning("Provjera zaliha započeta {StartedAt:u} je prekinuta gašenjem aplikacije.", run.StartedAtUtc);
        }

        await db.SaveChangesAsync(CancellationToken.None);

        Interlocked.CompareExchange(ref _unsavedRun, null, unsavedRun);
    }

    private async Task<BackgroundJobRunEntity?> TryStartAsync(IAppDbContext db, BackgroundJobTrigger trigger)
    {
        // Samo da uobičajen slučaj prođe bez greške baze. Dva zahtjeva mogu oba ovdje proći;
        // tada odlučuje jedinstven indeks.
        if (await db.BackgroundJobRuns.AnyAsync(x => x.JobName == JobName && x.Status == BackgroundJobStatus.Running))
            return null;

        var run = new BackgroundJobRunEntity
        {
            JobName = JobName,
            Trigger = trigger,
            Status = BackgroundJobStatus.Running,
            StartedAtUtc = UtcNow
        };

        db.BackgroundJobRuns.Add(run);

        try
        {
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateException ex) when (IsAlreadyRunning(ex))
        {
            return null;
        }

        return run;
    }

    private async Task ExecuteAsync(BackgroundJobRunEntity run)
    {
        var stopping = lifetime.ApplicationStopping;

        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();

            var created = await sender.Send(new RunDailyStockCheckCommand(), stopping);

            Finish(run, BackgroundJobStatus.Succeeded, createdCount: created);
            logger.LogInformation("Provjera zaliha je završena. Novih obavijesti: {Count}.", created);
        }
        catch (Exception ex) when (stopping.IsCancellationRequested)
        {
            Finish(run, BackgroundJobStatus.Failed, errorMessage: InterruptedMessage);
            logger.LogWarning(ex, "Provjera zaliha je prekinuta gašenjem aplikacije.");
        }
        catch (Exception ex)
        {
            Finish(run, BackgroundJobStatus.Failed, errorMessage: GetErrorMessage(ex));
            logger.LogError(ex, "Provjera zaliha nije uspjela.");
        }
    }

    private async Task SaveFinishedAsync(IAppDbContext db, BackgroundJobRunEntity run)
    {
        try
        {
            // Bez tokena: završetak se mora upisati i dok se aplikacija gasi
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            // Red je u bazi ostao "u toku" i blokirao bi sva sljedeća pokretanja, pa se snimi prije sljedećeg
            _unsavedRun = run;
            logger.LogError(ex, "Završetak provjere zaliha nije snimljen. Pokušava se ponovo prije sljedećeg pokretanja.");
        }
    }

    private void Finish(
        BackgroundJobRunEntity run,
        BackgroundJobStatus status,
        int? createdCount = null,
        string? errorMessage = null)
    {
        run.Status = status;
        run.FinishedAtUtc = UtcNow;
        run.CreatedCount = createdCount;
        run.ErrorMessage = errorMessage;
    }

    // Naše poruke su napisane za korisnika; ostale (npr. od baze) mogu otkriti detalje sistema
    private static string GetErrorMessage(Exception ex)
    {
        if (ex is not (MarketNotFoundException or MarketConflictException or MarketBusinessRuleException))
            return UnexpectedErrorMessage;

        const int max = BackgroundJobRunEntity.Constraints.ErrorMessageMaxLength;

        return ex.Message.Length <= max ? ex.Message : ex.Message[..max];
    }

    // 2601 = duplikat u jedinstvenom indeksu
    private static bool IsAlreadyRunning(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 } sql
        && sql.Message.Contains(BackgroundJobRunConfiguration.SingleRunningIndexName, StringComparison.Ordinal);
}
