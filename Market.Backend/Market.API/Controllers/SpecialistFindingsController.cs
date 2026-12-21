using Market.Application.Modules.SpecialistFindings.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

// Nalaz uvijek pripada pacijentu -> ruta ugnijezdjena pod pacijenta
[ApiController]
[Route("Patients/{patientId:int}/Findings")]
[Authorize(Policy = PolicyNames.Doctor)]
public class SpecialistFindingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListFindingsQueryDto>> List(int patientId, [FromQuery] ListFindingsQuery query, CancellationToken ct)
    {
        // PatientId uvijek iz rute (pregazi eventualni ?patientId= iz query stringa)
        query.PatientId = patientId;
        return await sender.Send(query, ct);
    }
}
