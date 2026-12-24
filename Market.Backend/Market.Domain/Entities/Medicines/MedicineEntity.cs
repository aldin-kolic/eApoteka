using Market.Domain.Common;

namespace Market.Domain.Entities.Medicines;

public sealed class MedicineEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string AtcCode { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public bool IsOnList { get; set; }
    public int PackageSize { get; set; }

    // Koliko jedinica (i.j.) ima jedan komad, npr. pen inzulina 300; null = dozira se u komadima (tablete, udisaji)
    public int? UnitsPerPiece { get; set; }
    public decimal Price { get; set; }
    public decimal? ParticipationAmount { get; set; }
    public int MinStockLevel { get; set; }
    public ICollection<StockBatchEntity> StockBatches { get; set; } = new List<StockBatchEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int AtcCodeLength = 7;
        public const int FormMaxLength = 50;
        public const int ManufacturerMaxLength = 100;
    }
}