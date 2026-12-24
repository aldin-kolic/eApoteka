namespace Market.Domain.Entities.Therapies;

/// <summary>
/// Pravila za doziranje "ujutro-podne-naveče": u komadima (npr. "1-0-1") ili u jedinicama za inzulin (npr. "12-0-20").
/// </summary>
public static class Dosage
{
    /// <param name="dosage">Doziranje, npr. "1-0-1".</param>
    /// <param name="inUnits">true = jedinice (0-99 po uzimanju), false = komadi (0-9).</param>
    public static bool IsValid(string? dosage, bool inUnits = false)
    {
        if (dosage == null)
            return false;

        var parts = dosage.Split('-');
        if (parts.Length != 3)
            return false;

        var maxDigits = inUnits ? 2 : 1;
        if (!parts.All(p => IsAmount(p, maxDigits)))
            return false;

        // "0-0-0" nije doziranje
        return parts.Any(p => p != "0");
    }

    /// <summary>Ukupno komada ili jedinica dnevno. Poziva se samo za ispravno doziranje.</summary>
    public static int DailyDose(string dosage)
    {
        var parts = dosage.Split('-');
        return parts.Sum(x => int.Parse(x));
    }

    private static bool IsAmount(string part, int maxDigits)
    {
        if (part.Length < 1 || part.Length > maxDigits || !part.All(char.IsAsciiDigit))
            return false;

        // "05" ne prihvatamo, da ista doza uvijek bude zapisana isto
        return part.Length == 1 || part[0] != '0';
    }
}
