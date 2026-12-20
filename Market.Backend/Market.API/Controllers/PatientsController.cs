using Market.Application.Modules.Patients.Queries.GetById;
using Market.Application.Modules.Patients.Queries.List;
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

    [HttpGet("{id:int}")]
    public async Task<GetPatientByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var query = new GetPatientByIdQuery { Id = id };
        var result = await sender.Send(query, ct);
        return result;
    }
}