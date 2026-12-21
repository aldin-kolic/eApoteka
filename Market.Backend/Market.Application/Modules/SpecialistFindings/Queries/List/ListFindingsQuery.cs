namespace Market.Application.Modules.SpecialistFindings.Queries.List;

public sealed class ListFindingsQuery : BasePagedQuery<ListFindingsQueryDto>
{
    // Dolazi iz rute (Patients/{patientId}/Findings) - postavlja ga kontroler,
    // pa vrijednost poslana kroz query string (?patientId=) biva pregazena
    public int PatientId { get; set; }
}
