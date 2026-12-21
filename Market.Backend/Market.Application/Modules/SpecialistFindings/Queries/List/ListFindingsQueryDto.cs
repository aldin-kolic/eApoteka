namespace Market.Application.Modules.SpecialistFindings.Queries.List;

public sealed class ListFindingsQueryDto
{
    public required int Id { get; init; }
    public required DateOnly FindingDate { get; init; }
    public required string SpecialistName { get; init; }
    public required string Specialty { get; init; }
    public required string DiagnosisCode { get; init; }
    public required string Diagnosis { get; init; }
    public required string Description { get; init; }
}
