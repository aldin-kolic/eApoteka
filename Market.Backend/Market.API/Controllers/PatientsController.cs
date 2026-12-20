using Market.Application.Modules.Patients.Queries.GetById;
using Market.Application.Modules.Patients.Queries.JmbgAvailable;
using Market.Application.Modules.Patients.Queries.List;
using Market.Application.Modules.Patients.Commands.Create;
using Market.Application.Modules.Patients.Commands.Update;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Doctor)]
public class PatientsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListPatientsQueryDto>> List([FromQuery] ListPatientsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpGet("jmbg-available")]
    public async Task<JmbgAvailableQueryDto> JmbgAvailable([FromQuery] JmbgAvailableQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetPatientByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var query = new GetPatientByIdQuery { Id = id };
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreatePatientCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdatePatientCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }
}