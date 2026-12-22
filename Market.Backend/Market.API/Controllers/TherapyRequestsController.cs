using Market.Application.Modules.TherapyRequests.Commands.Approve;
using Market.Application.Modules.TherapyRequests.Commands.Create;
using Market.Application.Modules.TherapyRequests.Commands.Reject;
using Market.Application.Modules.TherapyRequests.Queries.ListMy;
using Market.Application.Modules.TherapyRequests.Queries.List;
using Market.Application.Modules.TherapyRequests.Queries.GetById;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("TherapyRequests")]
public class TherapyRequestsController(ISender sender) : ControllerBase
{
    [HttpGet("my")]
    [Authorize(Policy = PolicyNames.Patient)]
    public async Task<PageResult<ListMyTherapyRequestsQueryDto>> ListMy([FromQuery] ListMyTherapyRequestsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Patient)]
    public async Task<ActionResult<int>> Create(CreateTherapyRequestCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(ListMy), null, new { id });
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<PageResult<ListTherapyRequestsQueryDto>> List([FromQuery] ListTherapyRequestsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<GetTherapyRequestByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var query = new GetTherapyRequestByIdQuery { Id = id };
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpPut("{id:int}/approve")]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<IActionResult> Approve(int id, CancellationToken ct)
    {
        await sender.Send(new ApproveTherapyRequestCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/reject")]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<IActionResult> Reject(int id, RejectTherapyRequestCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
