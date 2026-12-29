namespace Market.Application.Modules.Dispensings;

/// <summary>
/// Valute u kojima se može platiti izdavanje. Kursna lista ima i druge valute, ali apoteka naplaćuje samo u KM i EUR.
/// </summary>
public static class PaymentCurrencies
{
    public const string Bam = "BAM";
    public const string Eur = "EUR";

    public static readonly IReadOnlyList<string> All = [Bam, Eur];

    public static string Normalize(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    public static bool IsAllowed(string? code) => All.Contains(Normalize(code));
}
