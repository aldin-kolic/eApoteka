namespace Market.Application.Modules.Stock.Queries.ListBatches;

public sealed class ListStockBatchesQueryDto
{
    public required int Id { get; init; }
    public required int MedicineId { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string BatchNumber { get; init; }
    public required DateOnly ExpiryDate { get; init; }
    public required int QuantityReceived { get; init; }
    public required int QuantityAvailable { get; init; }
    public required bool IsExpired { get; init; }
    public required bool IsExpiringSoon { get; init; }
}
