using Market.Application.Modules.Medicines.Commands.Create;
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
}