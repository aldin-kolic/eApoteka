namespace Market.Application.Modules.Settings.Pharmacy.Queries.Get;

public sealed class GetPharmacyQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public required string City { get; init; }
    public required string Phone { get; init; }
    public required string Email { get; init; }
    public required string? WorkingHours { get; init; }
}
