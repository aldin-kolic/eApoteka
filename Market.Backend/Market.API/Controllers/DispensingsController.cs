using Market.Application.Modules.Dispensings.Commands.Cancel;
using Market.Application.Modules.Dispensings.Commands.Create;
using Market.Application.Modules.Dispensings.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("Dispensings")]
[Authorize(Policy = PolicyNames.Pharmacist)]
public class DispensingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListDispensingsQueryDto>> List([FromQuery] ListDispensingsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateDispensingCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Nema GetById za izdavanje -> Location pokazuje na listu izdavanja pacijenta
        return CreatedAtAction(nameof(List), new { patientId = command.PatientId }, new { id });
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancelDispensingCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
