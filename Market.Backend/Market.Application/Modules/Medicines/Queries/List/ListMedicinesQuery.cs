namespace Market.Application.Modules.Medicines.Queries.List;

public sealed class ListMedicinesQuery : BasePagedQuery<ListMedicinesQueryDto>
{
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
}