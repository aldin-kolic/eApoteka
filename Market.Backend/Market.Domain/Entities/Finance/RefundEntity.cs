using Market.Domain.Common;

namespace Market.Domain.Entities.Finance;

/// <summary>
/// Povrat novca kod storna izdavanja. Uvijek se vraća cijela uplata, u istoj valuti i po kursu te uplate:
/// pacijent dobije tačno onoliko koliko je dao, bez obzira na današnji kurs.
/// Ko je, kada i zašto stornirao piše na izdavanju.
/// </summary>
public sealed class RefundEntity : BaseEntity
{
    public int PaymentId { get; set; }
    public PaymentEntity Payment { get; set; } = null!;

    public int CurrencyId { get; set; }
    public CurrencyEntity Currency { get; set; } = null!;

    /// <summary>Vraćeni iznos, u valuti uplate.</summary>
    public decimal Amount { get; set; }

    /// <summary>Isti iznos u KM.</summary>
    public decimal AmountInBam { get; set; }

    /// <summary>Kurs primijenjen pri povratu: prepisan sa uplate.</summary>
    public decimal ExchangeRate { get; set; }
}
