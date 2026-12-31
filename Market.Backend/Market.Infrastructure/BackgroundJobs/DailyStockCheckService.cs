using Market.Application.Modules.Stock.Commands.RunDailyCheck;
using Market.Shared.Options;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.BackgroundJobs;

/// <summary>
/// Pokreće dnevnu provjeru zaliha i rokova: jednom po startu aplikacije, pa svaki dan u podešeno vrijeme.
/// Sama provjera je u <see cref="RunDailyStockCheckCommand"/>.
/// </summary>
public sealed class DailyStockCheckService(
    IServiceScopeFactory scopeFactory,
    IOptions<DailyStockCheckOptions> options,
    TimeProvider timeProvider,
    ILogger<DailyStockCheckService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            logger.LogInformation("Dnevna provjera zaliha je isključena.");
            return;
        }

        var runAt = options.Value.GetRunAt();

        // Ako je aplikacija u zadano vrijeme bila ugašena, provjera se nadoknadi pri startu
        await RunCheckAsync(stoppingToken);

        var nextRun = DailySchedule.GetNextRun(LocalNow, runAt);

        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Sljedeća dnevna provjera zaliha: {NextRun:dd.MM.yyyy HH:mm}.", nextRun);

            await Task.Delay(GetDelayUntil(nextRun), timeProvider, stoppingToken);
            await RunCheckAsync(stoppingToken);

            // Tajmer se smije probuditi djelić sekunde prerano; tada bi se po satu isti termin izračunao ponovo
            var now = LocalNow;
            nextRun = DailySchedule.GetNextRun(now > nextRun ? now : nextRun, runAt);
        }
    }

    private DateTime LocalNow => timeProvider.GetLocalNow().DateTime;

    private async Task RunCheckAsync(CancellationToken ct)
    {
        try
        {
            // Proces živi koliko i aplikacija, a DbContext smije samo koliko jedna provjera
            await using var scope = scopeFactory.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();

            var created = await sender.Send(new RunDailyStockCheckCommand(), ct);

            logger.LogInformation("Dnevna provjera zaliha je završena. Novih obavijesti: {Count}.", created);
        }
        // Neuhvaćen izuzetak bi ugasio cijelu aplikaciju. Prekid zbog gašenja aplikacije nije greška, pa ide dalje.
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogError(ex, "Dnevna provjera zaliha nije uspjela. Ponovo se pokreće u sljedećem terminu.");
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
