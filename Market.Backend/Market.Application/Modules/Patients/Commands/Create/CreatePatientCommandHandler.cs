using Market.Domain.Entities.Patients;

namespace Market.Application.Modules.Patients.Commands.Create;

public sealed class CreatePatientCommandHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<CreatePatientCommand, int>
{
    public async Task<int> Handle(CreatePatientCommand request, CancellationToken ct)
    {
        var jmbg = request.Jmbg.Trim();

        if (await db.Patients.AnyAsync(x => x.Jmbg == jmbg, ct))
        {
            throw new MarketConflictException("Pacijent s ovim JMBG-om već postoji.");
        }

        var patient = new PatientEntity
        {
            Jmbg = jmbg,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
            City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
            DoctorId = currentUser.UserId!.Value,
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync(ct);

        return patient.Id;
    }
}