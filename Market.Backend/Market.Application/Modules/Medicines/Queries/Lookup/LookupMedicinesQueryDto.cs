namespace Market.Application.Modules.Medicines.Queries.Lookup;

public sealed class LookupMedicinesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Form { get; init; }
}
