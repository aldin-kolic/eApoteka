namespace Market.Application.Modules.Stock.Queries.ListMedicines;

public sealed class ListStockMedicinesQuery : BasePagedQuery<ListStockMedicinesQueryDto>
{
    public int? MedicineId { get; init; }
    public string? Search { get; init; }
    public bool OnlyBelowMinimum { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
}
