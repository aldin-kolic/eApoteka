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
}
