namespace Market.Application.Modules.Patients.Commands.Update;

public sealed class UpdatePatientCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdatePatientCommand, Unit>
{
    public async Task<Unit> Handle(UpdatePatientCommand request, CancellationToken ct)
    {
        // Bez AsNoTracking: EF prati entitet pa SaveChanges zna sta je promijenjeno.
        // Tudji pacijent -> isti 404 kao nepostojeci (ne otkrivamo da postoji).
        var patient = await ctx.Patients
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.DoctorId == currentUser.UserId, ct);

        if (patient is null)
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.Id} ne postoji.");

        var jmbg = request.Jmbg.Trim();

        // Duplikat u cijeloj bazi, ali bez samog sebe (inace izmjena samo telefona -> 409)
        if (await ctx.Patients.AnyAsync(x => x.Jmbg == jmbg && x.Id != request.Id, ct))
            throw new MarketConflictException("Pacijent s ovim JMBG-om već postoji.");

        patient.Jmbg = jmbg;
        patient.FirstName = request.FirstName.Trim();
        patient.LastName = request.LastName.Trim();
        patient.DateOfBirth = request.DateOfBirth;
        patient.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        patient.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        patient.City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim();
        // DoctorId se namjerno ne mijenja

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
