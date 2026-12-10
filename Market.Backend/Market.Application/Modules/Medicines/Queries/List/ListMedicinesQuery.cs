namespace Market.Application.Modules.Medicines.Queries.List;

public sealed class ListMedicinesQuery : BasePagedQuery<ListMedicinesQueryDto>
{
    public string? Search { get; init; }
}