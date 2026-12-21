namespace Market.Application.Modules.Stock.Commands.CreateBatch;

public sealed class CreateStockBatchCommand : IRequest<int>
{
    public int MedicineId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int Quantity { get; set; }
}
