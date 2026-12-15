using Market.Domain.Common;

namespace Market.Domain.Entities.Medicines;

public sealed class StockBatchEntity : BaseEntity
{
    public int MedicineId { get; set; }
    public MedicineEntity Medicine { get; set; } = null!;
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int QuantityReceived { get; set; }
    public int QuantityAvailable { get; set; }

    public static class Constraints
    {
        public const int BatchNumberMaxLength = 50;
    }
}