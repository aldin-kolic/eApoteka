namespace Market.Application.Modules.Stock.Queries.ListMedicines;

public sealed class ListStockMedicinesQueryDto
{
    public required int MedicineId { get; init; }
    public required string Name { get; init; }
    public required string Form { get; init; }
    public required string AtcCode { get; init; }
    public required int MinStockLevel { get; init; }
    public required int TotalAvailable { get; init; }
    public required int ExpiredQuantity { get; init; }
    public required bool BelowMinimum { get; init; }
    public required DateOnly? NearestExpiry { get; init; }
    public required bool IsExpiringSoon { get; init; }

    /// <summary>Lijek s liste: plaća se participacija. Van liste: puna cijena.</summary>
    public required bool IsOnList { get; init; }

    /// <summary>Puna cijena jedne kutije, u KM.</summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>Koliko pacijent plaća po kutiji, u KM.</summary>
    public required decimal PatientPaysPerBox { get; init; }
}
