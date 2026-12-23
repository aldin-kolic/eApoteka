namespace Market.Application.Modules.Therapies.Commands.Create;

public sealed class CreateTherapyCommand : IRequest<int>
{
    public int PatientId { get; set; }
    public int? TherapyRequestId { get; set; }
    public int? SpecialistFindingId { get; set; }
    public string DiagnosisCode { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public int DurationDays { get; set; }
    public List<CreateTherapyItemDto> Items { get; set; } = [];
}
public sealed class CreateTherapyItemDto
{
    public int MedicineId { get; set; }
    public string Dosage { get; set; } = string.Empty;
    public string? Instructions { get; set; }
}