using Market.Domain.Entities.Dispensings;

namespace Market.Application.Modules.Dispensings.Queries.List;

public sealed class ListDispensingsQueryDto
{
    public required int Id { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string PharmacistName { get; init; }
    public required DispensingStatus Status { get; init; }

    /// <summary>Koliko je pacijent platio, u KM.</summary>
    public required decimal TotalToPay { get; init; }

    /// <summary>Null = izdavanje od 0 KM, bez uplate. Storno vraća tačno ovaj iznos.</summary>
    public required ListDispensingsQueryPaymentDto? Payment { get; init; }

    /// <summary>Null = izdavanje nije stornirano.</summary>
    public required ListDispensingsQueryCancellationDto? Cancellation { get; init; }
    public required IReadOnlyList<ListDispensingsQueryItemDto> Items { get; init; }
}

public sealed class ListDispensingsQueryPaymentDto
{
    /// <summary>BAM ili EUR.</summary>
    public required string CurrencyCode { get; init; }
    public required decimal Amount { get; init; }

    /// <summary>Kurs prema KM u trenutku uplate.</summary>
    public required decimal ExchangeRate { get; init; }
}

public sealed class ListDispensingsQueryCancellationDto
{
    public required DateTime CancelledAtUtc { get; init; }
    public required string CancelledByName { get; init; }
    public required string Reason { get; init; }
}

/// <summary>Kutije iz jedne serije: lijek izdat iz dvije serije ima dvije stavke.</summary>
public sealed class ListDispensingsQueryItemDto
{
    public required int Id { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string BatchNumber { get; init; }

    /// <summary>Broj kutija.</summary>
    public required int Quantity { get; init; }
}
