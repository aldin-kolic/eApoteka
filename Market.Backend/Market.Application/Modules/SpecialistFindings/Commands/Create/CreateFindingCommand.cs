namespace Market.Application.Modules.SpecialistFindings.Commands.Create;

public sealed class CreateFindingCommand : IRequest<int>
{
    // Dolazi iz rute (Patients/{patientId}/Findings) - postavlja ga kontroler
    [JsonIgnore]
    public int PatientId { get; set; }
    public DateOnly FindingDate { get; set; }
    public string SpecialistName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string DiagnosisCode { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
