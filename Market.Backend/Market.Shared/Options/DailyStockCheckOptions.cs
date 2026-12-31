using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Market.Shared.Options;

/// <summary>
/// Sekcija "DailyStockCheck": dnevna provjera zaliha i rokova trajanja u pozadini.
/// </summary>
public sealed class DailyStockCheckOptions
{
    public const string SectionName = "DailyStockCheck";

    private const string TimeFormat = "HH:mm";

    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Lokalno vrijeme pokretanja, "HH:mm". Namjerno string, a ne TimeOnly: prazna vrijednost bi se kao
    /// TimeOnly bez greške pročitala kao ponoć, a ovako zaustavi start aplikacije.
    /// </summary>
    [Required(ErrorMessage = "DailyStockCheck:Time je obavezno (HH:mm, npr. 07:00).")]
    [RegularExpression("([01][0-9]|2[0-3]):[0-5][0-9]", ErrorMessage = "DailyStockCheck:Time mora biti u formatu HH:mm (npr. 07:00).")]
    public string Time { get; init; } = "07:00";

    // Metoda, a ne svojstvo: validacija čita sva svojstva, pa bi neispravno vrijeme puklo prije jasne poruke
    public TimeOnly GetRunAt() => TimeOnly.ParseExact(Time, TimeFormat, CultureInfo.InvariantCulture);
}
