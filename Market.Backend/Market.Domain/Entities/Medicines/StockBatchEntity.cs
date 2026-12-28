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

    /// <summary>
    /// SQL Server je mijenja pri svakoj izmjeni reda. Ako dva farmaceuta izdaju iz iste serije u isto vrijeme,
    /// drugi snima preko stare verzije i dobije grešku, umjesto da se ista kutija izda dva puta.
    /// </summary>
    public byte[] RowVersion { get; set; } = [];

    public static class Constraints
    {
        public const int BatchNumberMaxLength = 50;
    }
}