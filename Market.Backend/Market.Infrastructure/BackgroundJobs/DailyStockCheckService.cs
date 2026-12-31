using Market.Application.Abstractions;
using Market.Domain.Entities.BackgroundJobs;
using Market.Shared.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.BackgroundJobs;

/// <summary>
/// Pokreće dnevnu provjeru zaliha i rokova: jednom po startu aplikacije, pa svaki dan u podešeno vrijeme.
/// Samo čeka termin; pokretanje i evidenciju vodi <see cref="IDailyStockCheckRunner"/>.
/// </summary>
public sealed class DailyStockCheckService(
    IDailyStockCheckRunner runner,
    IOptions<DailyStockCheckOptions> options,
    TimeProvider timeProvider,
    ILogger<DailyStockCheckService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // I kad je dnevna provjera isključena: zaostao red bi blokirao ručno pokretanje
        await CloseStaleRunsAsync();

        if (!options.Value.Enabled)
        {
            logger.LogInformation("Dnevna provjera zaliha je isključena.");
            return;
        }

        var runAt = options.Value.GetRunAt();

        // Ako je aplikacija u zadano vrijeme bila ugašena, provjera se nadoknadi pri startu
        await RunCheckAsync(BackgroundJobTrigger.Startup);

        var nextRun = DailySchedule.GetNextRun(LocalNow, runAt);

        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Sljedeća dnevna provjera zaliha: {NextRun:dd.MM.yyyy HH:mm}.", nextRun);

            await Task.Delay(GetDelayUntil(nextRun), timeProvider, stoppingToken);
            await RunCheckAsync(BackgroundJobTrigger.Scheduled);

            // Tajmer se smije probuditi djelić sekunde prerano; tada bi se po satu isti termin izračunao ponovo
            var now = LocalNow;
            nextRun = DailySchedule.GetNextRun(now > nextRun ? now : nextRun, runAt);
        }
    }

    private DateTime LocalNow => timeProvider.GetLocalNow().DateTime;

    private async Task RunCheckAsync(BackgroundJobTrigger trigger)
    {
        try
        {
            if (await runner.RunAsync(trigger) is null)
                logger.LogWarning("Provjera zaliha već radi, pa je ovaj termin preskočen.");
        }
        // Greške same provjere hvata runner; ovdje stižu greške evidencije (npr. baza nije dostupna).
        // Neuhvaćen izuzetak bi ugasio cijelu aplikaciju.
        catch (Exception ex)
        {
            logger.LogError(ex, "Provjera zaliha nije pokrenuta. Ponovo se pokreće u sljedećem terminu.");
        }
    }

    private async Task CloseStaleRunsAsync()
    {
        try
        {
            await runner.CloseStaleRunsAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Prekinuta pokretanja nisu zatvorena. Pokušava se ponovo prije sljedećeg pokretanja.");
        }
    }

    /// <summary>
    /// Razlika se računa u UTC-u: u noći pomjeranja sata između dva termina prođe 23 ili 25 sati.
    /// </summary>
    private TimeSpan GetDelayUntil(DateTime localTime)
    {
        var zone = timeProvider.LocalTimeZone;

        // Vrijeme koje se u proljeće preskoči (npr. 02:30) ne postoji
        if (zone.IsInvalidTime(localTime))
            localTime = localTime.AddHours(1);

        var delay = TimeZoneInfo.ConvertTimeToUtc(localTime, zone) - timeProvider.GetUtcNow().UtcDateTime;

        return delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
    }
}
