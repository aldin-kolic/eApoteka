namespace Market.Application.Modules.BackgroundJobs.Commands.RunDailyStockCheck;

/// <summary>
/// Ručno pokretanje dnevne provjere zaliha. Čeka kraj i vraća rezultat; neuspjela provjera je takođe rezultat
/// (Status = Failed), a ne greška zahtjeva.
/// </summary>
public sealed class RunDailyStockCheckNowCommand : IRequest<BackgroundJobRunDto>
{
}
