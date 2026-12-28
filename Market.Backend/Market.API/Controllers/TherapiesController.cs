using Market.Application.Modules.Therapies.Commands.Create;
using Market.Application.Modules.Therapies.Queries.GetPdf;
using Market.Application.Modules.Therapies.Queries.List;
using Market.Application.Modules.Therapies.Queries.ListMy;
using Market.Application.Modules.Therapies.Queries.Lookup;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
public class TherapiesController(ISender sender) : ControllerBase
{
    [HttpGet("Therapies/my")]
    [Authorize(Policy = PolicyNames.Patient)]
    public async Task<PageResult<ListMyTherapiesQueryDto>> ListMy([FromQuery] ListMyTherapiesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    // Bez policy-ja, jer PDF preuzimaju i doktor i pacijent; ko smije koju terapiju provjerava handler (ostali -> 404)
    [HttpGet("Therapies/{id:int}/pdf")]
    [Authorize]
    public async Task<IActionResult> GetPdf(int id, CancellationToken ct)
    {
        var pdf = await sender.Send(new GetTherapyPdfQuery { Id = id }, ct);
        return File(pdf, "application/pdf", $"terapija-{id}.pdf");
    }

    // POST iako samo čita: kod može biti JMBG, a adresa zahtjeva (za razliku od tijela) završi u logovima
    [HttpPost("Therapies/lookup")]
    [Authorize(Policy = PolicyNames.Pharmacist)]
    public async Task<LookupTherapiesQueryDto> Lookup(LookupTherapiesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("Patients/{patientId:int}/Therapies")]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<PageResult<ListTherapiesQueryDto>> List(int patientId, [FromQuery] ListTherapiesQuery query, CancellationToken ct)
    {
        // PatientId uvijek iz rute (pregazi eventualni ?patientId= iz query stringa)
        query.PatientId = patientId;
        return await sender.Send(query, ct);
    }

    [HttpPost("Therapies")]
    [Authorize(Policy = PolicyNames.Doctor)]
    public async Task<ActionResult<int>> Create(CreateTherapyCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Nema GetById za terapiju -> Location pokazuje na listu terapija pacijenta
        return CreatedAtAction(nameof(List), new { patientId = command.PatientId }, new { id });
    }
}
