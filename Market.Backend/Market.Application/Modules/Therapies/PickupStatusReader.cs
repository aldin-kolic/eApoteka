using Market.Domain.Entities.Dispensings;

namespace Market.Application.Modules.Therapies;

/// <param name="AllowedNow">Koliko kutija se smije izdati danas.</param>
/// <param name="Remaining">Koliko kutija pacijent još može podići do kraja terapije (bez propuštenih mjeseci).</param>
/// <param name="NextDate">Prvi dan poslije današnjeg kad se otvara novo podizanje; null = nema ga.</param>
public sealed record PickupStatus(int AllowedNow, int Remaining, DateOnly? NextDate);

/// <summary>
/// Čita iz baze propisano i do sada izdato, pa po pravilima iz PickupSchedule računa šta se još može podići.
/// Koriste ga izdavanje, pretraga u apoteci i "Moje terapije", da svuda važi isti broj.
/// </summary>
public static class PickupStatusReader
{
    /// <returns>Id stavke terapije -> stanje.</returns>
    public static async Task<Dictionary<int, PickupStatus>> GetPickupStatusesAsync(
        this IAppDbContext ctx, IReadOnlyCollection<int> therapyIds, TimeProvider timeProvider, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        // IgnoreQueryFilters: računa se i za lijek koji je poslije propisivanja obrisan iz šifarnika
        var items = await ctx.TherapyItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Therapy)
            .Include(x => x.Medicine)
            .Where(x => therapyIds.Contains(x.TherapyId) && !x.IsDeleted)
            .ToListAsync(ct);

        var itemIds = items.Select(x => x.Id).ToList();

        // Stornirano izdavanje se ne računa: kutije su vraćene
        var dispensed = await ctx.DispensingItems
            .AsNoTracking()
            .Where(x => x.TherapyItemId != null
                        && itemIds.Contains(x.TherapyItemId.Value)
                        && x.Dispensing.Status == DispensingStatus.Completed)
            .Select(x => new { TherapyItemId = x.TherapyItemId!.Value, x.Dispensing.CreatedAtUtc, x.Quantity })
            .ToListAsync(ct);

        // Vrijeme je u bazi u UTC, a mjeseci terapije se broje po lokalnom datumu
        var pickups = dispensed.ToLookup(
            x => x.TherapyItemId,
            x => new Pickup(
                DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(x.CreatedAtUtc, timeProvider.LocalTimeZone)),
                x.Quantity));

        return items.ToDictionary(x => x.Id, item =>
        {
            var upcoming = PickupSchedule.Upcoming(
                item, item.Therapy.StartDate, item.Therapy.DurationDays, pickups[item.Id].ToList(), today);

            return new PickupStatus(
                AllowedNow: upcoming.FirstOrDefault(x => x.Date == today)?.Boxes ?? 0,
                Remaining: upcoming.Sum(x => x.Boxes),
                NextDate: upcoming.FirstOrDefault(x => x.Date > today)?.Date);
        });
    }
}
