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
}
