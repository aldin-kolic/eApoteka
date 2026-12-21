using Market.Application.Modules.SpecialistFindings.Commands.Create;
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

    [HttpPost]
    public async Task<ActionResult<int>> Create(int patientId, CreateFindingCommand command, CancellationToken ct)
    {
        command.PatientId = patientId;
        int id = await sender.Send(command, ct);

        // Nema GetById za nalaz (issue ga ne trazi) -> Location pokazuje na listu nalaza pacijenta
        return CreatedAtAction(nameof(List), new { patientId }, new { id });
    }
}
