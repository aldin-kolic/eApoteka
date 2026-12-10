using Market.Application.Modules.Medicines.Commands.Create;
using Market.Application.Modules.Medicines.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MedicinesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<int> Create(CreateMedicineCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return id;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<ListMedicinesQueryDto>> List([FromQuery] ListMedicinesQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }
}