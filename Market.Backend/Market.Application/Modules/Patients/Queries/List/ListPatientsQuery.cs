namespace Market.Application.Modules.Patients.Queries.List;

public sealed class ListPatientsQuery : BasePagedQuery<ListPatientsQueryDto>
{
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
}