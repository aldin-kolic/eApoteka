namespace Market.Application.Modules.Stock.Queries.ListBatches;

public sealed class ListStockBatchesQuery : BasePagedQuery<ListStockBatchesQueryDto>
{
    public int? MedicineId { get; init; }
    public ExpiryStatus ExpiryStatus { get; init; } = ExpiryStatus.All;
    public bool OnlyAvailable { get; init; } = true;
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
}
