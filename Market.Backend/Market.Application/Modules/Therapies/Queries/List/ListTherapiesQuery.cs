namespace Market.Application.Modules.Therapies.Queries.List;

public sealed class ListTherapiesQuery : BasePagedQuery<ListTherapiesQueryDto>
{
    // Dolazi iz rute (Patients/{patientId}/Therapies) - postavlja ga kontroler
    public int PatientId { get; set; }
}
