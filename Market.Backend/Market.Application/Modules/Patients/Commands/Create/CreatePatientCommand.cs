namespace Market.Application.Modules.Patients.Commands.Create;

public sealed class CreatePatientCommand : IRequest<int>
{
    public string Jmbg { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
}