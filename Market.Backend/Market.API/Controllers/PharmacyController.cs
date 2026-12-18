using Market.Application.Modules.Settings.Pharmacy.Commands.Update;
using Market.Application.Modules.Settings.Pharmacy.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// The pharmacy's details (one row). [Authorize] is set per action, not on the class,
/// because reading is public and only changing is for the administrator.
/// </summary>
[ApiController]
[Route("[controller]")]
public class PharmacyController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<GetPharmacyQueryDto> Get(CancellationToken ct)
    {
        return await sender.Send(new GetPharmacyQuery(), ct);
    }

    [HttpPut]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<IActionResult> Update(UpdatePharmacyCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }
}
