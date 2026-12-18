namespace Market.Application.Modules.Settings.Pharmacy.Commands.Update;

public sealed class UpdatePharmacyCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdatePharmacyCommand, Unit>
{
    public async Task<Unit> Handle(UpdatePharmacyCommand request, CancellationToken ct)
    {
        // Bez AsNoTracking: red mijenjamo, pa EF mora pratiti izmjene za SaveChanges.
        var pharmacy = await ctx.Pharmacies.FirstOrDefaultAsync(ct);

        if (pharmacy is null)
            throw new MarketNotFoundException("Podaci o apoteci nisu podeseni.");

        pharmacy.Name = request.Name.Trim();
        pharmacy.Address = request.Address.Trim();
        pharmacy.City = request.City.Trim();
        pharmacy.Phone = request.Phone.Trim();
        pharmacy.Email = request.Email.Trim();

        // Prazno radno vrijeme cuvamo kao null ("nije uneseno"), a ne kao "".
        pharmacy.WorkingHours = string.IsNullOrWhiteSpace(request.WorkingHours)
            ? null
            : request.WorkingHours.Trim();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
