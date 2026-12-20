namespace Market.Application.Modules.Patients.Queries.JmbgAvailable;

public sealed class JmbgAvailableQueryHandler(IAppDbContext ctx)
    : IRequestHandler<JmbgAvailableQuery, JmbgAvailableQueryDto>
{
    public async Task<JmbgAvailableQueryDto> Handle(JmbgAvailableQuery request, CancellationToken ct)
    {
        var jmbg = request.Jmbg.Trim();

        // Provjera u CIJELOJ bazi (JMBG je jedinstven za sve doktore), bez filtera po doktoru.
        // Vracamo samo da/ne - ne otkrivamo ciji je pacijent.
        // Ispravnost formata provjerava sinhroni validator; ovdje samo "da li je zauzet".
        var taken = await ctx.Patients
            .AnyAsync(x => x.Jmbg == jmbg && x.Id != request.ExcludeId, ct);

        return new JmbgAvailableQueryDto { Available = !taken };
    }
}
