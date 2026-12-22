using Market.Application.Modules.TherapyRequests.Commands.Create;
using Market.Application.Modules.TherapyRequests.Queries.ListMy;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("TherapyRequests")]
[Authorize(Policy = PolicyNames.Patient)]
public class TherapyRequestsController(ISender sender) : ControllerBase
{
    [HttpGet("my")]
    public async Task<PageResult<ListMyTherapyRequestsQueryDto>> ListMy([FromQuery] ListMyTherapyRequestsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateTherapyRequestCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Nema GetById za zahtjev (issue ga ne trazi) -> Location pokazuje na listu vlastitih zahtjeva
        return CreatedAtAction(nameof(ListMy), null, new { id });
    }
}
