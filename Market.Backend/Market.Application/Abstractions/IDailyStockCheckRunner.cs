using Market.Domain.Entities.BackgroundJobs;

namespace Market.Application.Abstractions;

/// <summary>
/// Pokreće dnevnu provjeru zaliha i vodi evidenciju o svakom pokretanju. Nikad ne rade dvije provjere istovremeno.
/// </summary>
public interface IDailyStockCheckRunner
{
    /// <summary>
    /// Vraća završeno pokretanje (Succeeded ili Failed), ili null ako provjera već radi.
    /// Greška u provjeri se upiše u evidenciju i ne baca se dalje. Nema CancellationToken jer se jednom
    /// započeta provjera prekida samo gašenjem aplikacije, a ne zatvaranjem stranice.
    /// </summary>
    Task<BackgroundJobRunEntity?> RunAsync(BackgroundJobTrigger trigger);

    /// <summary>
    /// Zatvara redove koji su ostali "u toku" iako provjera više ne radi (npr. aplikacija je ugašena usred provjere).
    /// </summary>
    Task CloseStaleRunsAsync();
}
