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
}
