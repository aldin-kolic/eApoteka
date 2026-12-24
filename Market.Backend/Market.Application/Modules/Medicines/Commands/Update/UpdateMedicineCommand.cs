namespace Market.Application.Modules.Medicines.Commands.Update;

public sealed class UpdateMedicineCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AtcCode { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public bool IsOnList { get; set; }
    public int PackageSize { get; set; }
    public int? UnitsPerPiece { get; set; }
    public decimal Price { get; set; }
    public decimal? ParticipationAmount { get; set; }
    public int MinStockLevel { get; set; }
}
