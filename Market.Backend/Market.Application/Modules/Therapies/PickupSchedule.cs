using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.Therapies;

/// <summary>Koliko kutija je podignuto (ili se može podići) nekog dana.</summary>
public sealed record Pickup(DateOnly Date, int Boxes);

/// <summary>
/// Koliko kutija pacijent smije podići. Terapija se dijeli na mjesece (30 dana od početka) i podiže se samo za
/// TEKUĆI mjesec: ranije se ne može, a mjesec u kojem ništa nije podignuto propada.
/// Od potrebne količine se oduzima ono što je pacijentu ostalo iz ranije podignutih kutija.
/// Primjer: 1 tableta dnevno, 90 dana, kutija od 28. Redovno podizanje: 2, 1, 1. Dolazak tek u trećem mjesecu: 2.
/// </summary>
public static class PickupSchedule
{
    public const int PeriodDays = 30;

    /// <summary>Koliko kutija se smije izdati na zadani dan; 0 ako terapija nije počela ili je završena.</summary>
    /// <param name="pickups">Šta je po ovoj stavci već izdato (bez storniranih izdavanja).</param>
    public static int AllowedBoxes(
        TherapyItemEntity item, DateOnly startDate, int durationDays, IReadOnlyCollection<Pickup> pickups, DateOnly today)
    {
        if (today < startDate || today >= startDate.AddDays(durationDays))
            return 0;

        // Doza i sadržaj kutije su u istoj mjeri: u komadima, a za inzulin u jedinicama
        var dailyDose = Dosage.DailyDose(item.Dosage);
        var boxContent = item.Medicine.PackageSize * (item.Medicine.UnitsPerPiece ?? 1);
        var currentPeriod = PeriodOf(today);

        var leftover = 0;
        for (var period = 0; period < currentPeriod; period++)
            // Max: ako je mjesec propušten, ne ostaje ni višak ni dug
            leftover = Math.Max(0, leftover + PickedUp(period) - Dose(period));

        var missing = Dose(currentPeriod) - leftover - PickedUp(currentPeriod);
        if (missing <= 0)
            return 0;

        var boxes = (missing + boxContent - 1) / boxContent;

        // Pakovanje je iz šifarnika i moglo se promijeniti, zato ukupno nikad više od propisanog
        return Math.Clamp(item.BoxesNeeded - pickups.Sum(x => x.Boxes), 0, boxes);

        int PeriodOf(DateOnly date) => (date.DayNumber - startDate.DayNumber) / PeriodDays;
        int PickedUp(int period) => pickups.Where(x => PeriodOf(x.Date) == period).Sum(x => x.Boxes) * boxContent;
        // Zadnji mjesec može biti kraći od 30 dana
        int Dose(int period) => dailyDose * Math.Min(PeriodDays, durationDays - period * PeriodDays);
    }

    /// <summary>
    /// Šta pacijent još može podići, od zadanog dana do kraja terapije, ako ubuduće dolazi redovno.
    /// Zbir su preostale kutije (propušteni mjeseci se ne broje), a prvi datum poslije danas je sljedeće podizanje.
    /// </summary>
    public static IReadOnlyList<Pickup> Upcoming(
        TherapyItemEntity item, DateOnly startDate, int durationDays, IReadOnlyCollection<Pickup> pickups, DateOnly today)
    {
        var futurePeriods = Enumerable
            .Range(0, (durationDays + PeriodDays - 1) / PeriodDays)
            .Select(period => startDate.AddDays(period * PeriodDays))
            .Where(date => date > today);

        var all = pickups.ToList();
        var upcoming = new List<Pickup>();

        foreach (var date in futurePeriods.Prepend(today))
        {
            var boxes = AllowedBoxes(item, startDate, durationDays, all, date);
            if (boxes == 0)
                continue;

            var pickup = new Pickup(date, boxes);
            all.Add(pickup);
            upcoming.Add(pickup);
        }

        return upcoming;
    }
}
