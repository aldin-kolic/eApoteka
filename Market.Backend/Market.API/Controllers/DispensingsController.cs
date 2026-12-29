using Market.Application.Modules.Dispensings.Commands.Cancel;
using Market.Application.Modules.Dispensings.Commands.Create;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("Dispensings")]
[Authorize(Policy = PolicyNames.Pharmacist)]
public class DispensingsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateDispensingCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Pregled izdavanja dolazi u #24, pa zasad nema adrese za Location
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancelDispensingCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
