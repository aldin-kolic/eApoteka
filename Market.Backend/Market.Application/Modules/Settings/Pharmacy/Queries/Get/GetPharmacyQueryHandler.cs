namespace Market.Application.Modules.Settings.Pharmacy.Queries.Get;

public sealed class GetPharmacyQueryHandler(IAppDbContext ctx) : IRequestHandler<GetPharmacyQuery, GetPharmacyQueryDto>
{
    public async Task<GetPharmacyQueryDto> Handle(GetPharmacyQuery request, CancellationToken cancellationToken)
    {
        // Postoji samo jedan red (Id = 1, dolazi iz migracije), pa ne filtriramo po Id-u.
        var pharmacy = await ctx.Pharmacies
            .AsNoTracking()
            .Select(x => new GetPharmacyQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Address = x.Address,
                City = x.City,
                Phone = x.Phone,
                Email = x.Email,
                WorkingHours = x.WorkingHours,
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Red bi mogao nedostajati ako je neko rucno obrisao ili soft-deleteovao red u bazi.
        if (pharmacy == null)
            throw new MarketNotFoundException("Podaci o apoteci nisu podeseni.");

        return pharmacy;
    }
}
