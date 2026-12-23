namespace Market.Domain.Entities.Therapies;

/// <summary>
/// Pravila za doziranje "ujutro-podne-naveče", npr. "1-0-1".
/// </summary>
public static class Dosage
{
    public static bool IsValid(string? dosage)
    {
        if (dosage == null)
            return false;

        var parts = dosage.Split('-');
        if (parts.Length != 3)
            return false;

        // Dužina ide prva: za prazan dio p[0] bi bacio izuzetak
        if (!parts.All(p => p.Length == 1 && char.IsAsciiDigit(p[0])))
            return false;

        // "0-0-0" nije doziranje
        return parts.Any(p => p != "0");
    }

    /// <summary>Ukupan broj tableta dnevno. Poziva se samo za ispravno doziranje.</summary>
    public static int DailyDose(string dosage)
    {
        var parts = dosage.Split('-');
        return parts.Sum(x => int.Parse(x));
    }
}