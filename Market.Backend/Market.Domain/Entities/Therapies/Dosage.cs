namespace Market.Domain.Entities.Therapies;

/// <summary>
/// Pravila za doziranje "ujutro-podne-naveče", npr. "1-0-1".
/// </summary>
public static class Dosage
{
    public static bool IsValid(string? dosage)
    {
        // 1) null -> false
        if (dosage == null)
            return false;
        // 2) podijeli tekst po crtici; ako nema tačno 3 dijela -> false       
        var parts = dosage.Split('-');
        if(parts.Length != 3)
            return false;
        // 3) svaki dio mora biti tačno jedan znak, i to cifra; inače -> false
        if(!parts.All(p => p.Length == 1 && char.IsAsciiDigit(p[0])))
            return false;
        // 4) bar jedan dio mora biti različit od "0"
        return parts.Any(p => p != "0");
    }

    /// <summary>Ukupan broj tableta dnevno. Poziva se samo za ispravno doziranje.</summary>
    public static int DailyDose(string dosage)
    {
        // podijeli po crtici, pretvori dijelove u brojeve i saberi
        var parts = dosage.Split('-');
        return parts.Sum(x => int.Parse(x));
    }
}