using Market.Application.Modules.Therapies.Commands.Create;
using Market.Application.Modules.Therapies.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Authorize(Policy = PolicyNames.Doctor)]
public class TherapiesController(ISender sender) : ControllerBase
{
    [HttpGet("Patients/{patientId:int}/Therapies")]
    public async Task<PageResult<ListTherapiesQueryDto>> List(int patientId, [FromQuery] ListTherapiesQuery query, CancellationToken ct)
    {
        // PatientId uvijek iz rute (pregazi eventualni ?patientId= iz query stringa)
        query.PatientId = patientId;
        return await sender.Send(query, ct);
    }

    [HttpPost("Therapies")]
    public async Task<ActionResult<int>> Create(CreateTherapyCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Nema GetById za terapiju -> Location pokazuje na listu terapija pacijenta
        return CreatedAtAction(nameof(List), new { patientId = command.PatientId }, new { id });
    }
}
