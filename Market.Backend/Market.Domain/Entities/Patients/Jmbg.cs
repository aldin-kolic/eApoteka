namespace Market.Domain.Entities.Patients;

/// <summary>
/// Pravila za JMBG (DDMMGGG RR BBB K): provjera ispravnosti i datum rođenja koji JMBG nosi.
/// Jedino mjesto s ovom logikom - koriste je validatori (dodavanje i izmjena pacijenta) i seeder.
/// </summary>
public static class Jmbg
{
    /// <summary>
    /// JMBG je ispravan ako ima tačno 13 cifara, prvih 7 cifara je stvaran datum
    /// koji nije u budućnosti i kontrolna cifra odgovara.
    /// </summary>
    public static bool IsValid(string? jmbg)
    {
        // Pokriva null, dužinu, samo cifre i datum - ne ponavljamo te provjere ovdje.
        if (!TryGetDateOfBirth(jmbg, out _))
            return false;

        var expected = ControlDigit(jmbg![..12]);

        // -1: za ovih 12 cifara ne postoji ispravna kontrolna cifra.
        if (expected == -1)
            return false;

        return jmbg[12] - '0' == expected;
    }

    /// <summary>
    /// Čita datum rođenja iz prvih 7 cifara (DDMMGGG).
    /// GGG 900-999 znači 1900-1999, a 000-899 znači 2000-2899.
    /// Vraća false ako JMBG nema 13 cifara, ako datum ne postoji (npr. 31.02.) ili je u budućnosti.
    /// </summary>
    public static bool TryGetDateOfBirth(string? jmbg, out DateOnly dateOfBirth)
    {
        dateOfBirth = default;

        if (jmbg is null
            || jmbg.Length != PatientEntity.Constraints.JmbgLength
            || !jmbg.All(char.IsAsciiDigit))
            return false;

        var day = int.Parse(jmbg[0..2]);
        var month = int.Parse(jmbg[2..4]);
        var yyy = int.Parse(jmbg[4..7]);
        var year = yyy >= 900 ? 1000 + yyy : 2000 + yyy;

        // Provjera prije new DateOnly(...), koji bi za nemoguć datum bacio izuzetak.
        if (month < 1 || month > 12)
            return false;

        if (day < 1 || day > DateTime.DaysInMonth(year, month))
            return false;

        var date = new DateOnly(year, month, day);

        if (date > DateOnly.FromDateTime(DateTime.Today))
            return false;

        dateOfBirth = date;
        return true;
    }

    /// <summary>
    /// Kontrolna cifra (13. cifra) za prvih 12 cifara.
    /// Vraća -1 kada formula da 10 - takav JMBG ne postoji.
    /// </summary>
    private static int ControlDigit(string first12)
    {
        var d = first12.Select(c => c - '0').ToArray();

        var sum = 7 * (d[0] + d[6]) + 6 * (d[1] + d[7]) + 5 * (d[2] + d[8])
                + 4 * (d[3] + d[9]) + 3 * (d[4] + d[10]) + 2 * (d[5] + d[11]);

        var k = 11 - (sum % 11);

        return k switch
        {
            11 => 0,
            10 => -1,
            _ => k
        };
    }
}
