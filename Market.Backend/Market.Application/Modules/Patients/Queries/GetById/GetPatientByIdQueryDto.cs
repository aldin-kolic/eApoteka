namespace Market.Application.Modules.Patients.Queries.GetById;

public sealed class GetPatientByIdQueryDto
{
    public required int Id { get; init; }
    public required string Jmbg { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public required string? Phone { get; init; }
    public required string? Address { get; init; }
    public required string? City { get; init; }
}
