using Market.Application.Modules.Medicines.Commands.Create;
using Market.Application.Modules.Medicines.Commands.Delete;
using Market.Application.Modules.Medicines.Commands.Update;
using Market.Application.Modules.Medicines.Queries.GetById;
using Market.Application.Modules.Medicines.Queries.List;
using Market.Application.Modules.Medicines.Queries.Lookup;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MedicinesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateMedicineCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<ListMedicinesQueryDto>> List([FromQuery] ListMedicinesQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Svaki prijavljeni korisnik: vraca samo naziv i oblik, za izbor lijeka u formama
    [HttpGet("lookup")]
    [Authorize]
    public async Task<PageResult<LookupMedicinesQueryDto>> Lookup([FromQuery] LookupMedicinesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetMedicineByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var query = new GetMedicineByIdQuery { Id = id };
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteMedicineCommand { Id = id }, ct);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateMedicineCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }
}