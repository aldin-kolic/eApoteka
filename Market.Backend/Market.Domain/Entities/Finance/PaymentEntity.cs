using Market.Domain.Common;
using Market.Domain.Entities.Dispensings;

namespace Market.Domain.Entities.Finance;

/// <summary>
/// Uplata za jedno izdavanje. Cijeli iznos se plaća u jednoj valuti (KM ili EUR).
/// Izdavanje od 0 KM nema uplatu.
/// </summary>
public sealed class PaymentEntity : BaseEntity
{
    public int DispensingId { get; set; }
    public DispensingEntity Dispensing { get; set; } = null!;

    public int CurrencyId { get; set; }
    public CurrencyEntity Currency { get; set; } = null!;

    /// <summary>Iznos u valuti uplate, zaokružen na 2 decimale (npr. 25,05 EUR).</summary>
    public decimal Amount { get; set; }

    /// <summary>Isti iznos u KM, jednak <see cref="DispensingEntity.TotalToPay"/>.</summary>
    public decimal AmountInBam { get; set; }

    /// <summary>
    /// Kurs valute uplate prema KM koji je važio u trenutku uplate (1,95583 za EUR, 1 za KM).
    /// Čuva se da povrat ide po kursu originalne uplate, a ne po današnjem.
    /// </summary>
    public decimal ExchangeRate { get; set; }

    // null = izdavanje nije stornirano
    public RefundEntity? Refund { get; set; }
}
