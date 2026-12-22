using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Commands.Create;

public sealed class CreateTherapyRequestCommandHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<CreateTherapyRequestCommand, int>
{
    public async Task<int> Handle(CreateTherapyRequestCommand request, CancellationToken ct)
    {
        // Karton prijavljenog korisnika: iz njega uzimamo i pacijenta i doktora
        var patient = await db.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == currentUser.UserId, ct);

        if (patient is null)
        {
            throw new MarketConflictException("Vaš nalog nije povezan s kartonom pacijenta. Obratite se svom doktoru.");
        }

        if (!await db.Medicines.AnyAsync(x => x.Id == request.MedicineId, ct))
        {
            throw new MarketNotFoundException($"Lijek sa Id-om {request.MedicineId} ne postoji.");
        }

        // Samo Pending: poslije prihvacenog ili odbijenog zahtjeva pacijent smije poslati novi
        if (await db.TherapyRequests.AnyAsync(x => x.PatientId == patient.Id
                                                && x.MedicineId == request.MedicineId
                                                && x.Status == TherapyRequestStatus.Pending, ct))
        {
            throw new MarketConflictException("Već imate zahtjev na čekanju za ovaj lijek.");
        }

        var therapyRequest = new TherapyRequestEntity
        {
            PatientId = patient.Id,
            DoctorId = patient.DoctorId,
            MedicineId = request.MedicineId,
            Note = request.Note.Trim(),
        };
        db.TherapyRequests.Add(therapyRequest);
        await db.SaveChangesAsync(ct);

        return therapyRequest.Id;
    }
}
