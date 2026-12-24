namespace Market.Application.Modules.Medicines.Queries.GetById;

public sealed class GetMedicineByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string AtcCode { get; init; }
    public required string Form { get; init; }
    public required string Manufacturer { get; init; }
    public required bool IsOnList { get; init; }
    public required int PackageSize { get; init; }
    public required int? UnitsPerPiece { get; init; }
    public required decimal Price { get; init; }
    public required decimal? ParticipationAmount { get; init; }
    public required int MinStockLevel { get; init; }
}
