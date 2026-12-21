using Market.Application.Modules.Stock.Commands.CreateBatch;
using Market.Application.Modules.Stock.Queries.ListBatches;
using Market.Application.Modules.Stock.Queries.ListMedicines;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("Stock")]
[Authorize(Policy = PolicyNames.Pharmacist)]
public class StockController(ISender sender) : ControllerBase
{
    [HttpGet("batches")]
    public async Task<PageResult<ListStockBatchesQueryDto>> ListBatches([FromQuery] ListStockBatchesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("medicines")]
    public async Task<PageResult<ListStockMedicinesQueryDto>> ListMedicines([FromQuery] ListStockMedicinesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost("batches")]
    public async Task<ActionResult<int>> CreateBatch(CreateStockBatchCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Nema GetById za seriju (issue ga ne trazi) -> Location pokazuje na listu serija tog lijeka
        return CreatedAtAction(nameof(ListBatches), new { medicineId = command.MedicineId }, new { id });
    }
}
