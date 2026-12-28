namespace Market.Application.Modules.Stock.Queries.ListMedicines;

public sealed class ListStockMedicinesQuery : BasePagedQuery<ListStockMedicinesQueryDto>
{
    public int? MedicineId { get; init; }
    public string? Search { get; init; }
    /// <summary>false = samo lijekovi van liste (izbor pri izdavanju); null = svi.</summary>
    public bool? IsOnList { get; init; }
    public bool OnlyBelowMinimum { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
}
