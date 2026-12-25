using FluentValidation.Results;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.Therapies.Commands.Create;

public sealed class CreateTherapyCommandHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<CreateTherapyCommand, int>
{
    public async Task<int> Handle(CreateTherapyCommand request, CancellationToken ct)
    {
        // Samo svoj pacijent; tuđi i nepostojeći -> 404
        var patient = await db.Patients
            .AsNoTracking()
            .Where(x => x.Id == request.PatientId && x.DoctorId == currentUser.UserId)
            .Select(x => new { x.UserId })
            .FirstOrDefaultAsync(ct);

        if (patient is null)
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.PatientId} ne postoji.");

        // Nalaz nije obavezan, ali ako je poslan mora pripadati tom pacijentu
        if (request.SpecialistFindingId is not null)
        {
            if (!await db.SpecialistFindings.AnyAsync(x => x.Id == request.SpecialistFindingId && request.PatientId == x.PatientId, ct))
                throw new MarketNotFoundException($"Nalaz sa Id-om {request.SpecialistFindingId} ne postoji.");
        }

        // Jedan upit za sve lijekove; duplikate je već odbio validator
        var medicinesIds = request.Items.Select(l => l.MedicineId).ToList();

        var medicines = await db.Medicines
            .AsNoTracking()
            .Where(p => medicinesIds.Contains(p.Id))
            .Select(p => new { p.Id, p.PackageSize, p.UnitsPerPiece })
            .ToDictionaryAsync(p => p.Id, ct);

        if (medicines.Count != medicinesIds.Count)
            throw new MarketNotFoundException("Jedan ili više lijekova ne postoji.");

        // Dvocifrene doze su dozvoljene samo za lijekove u jedinicama (inzulin)
        var dosageErrors = request.Items
            .Select((item, index) => (item, index))
            .Where(x => !Dosage.IsValid(x.item.Dosage, medicines[x.item.MedicineId].UnitsPerPiece.HasValue))
            .Select(x => new ValidationFailure($"Items[{x.index}].Dosage", "Ovaj lijek se dozira u komadima, najviše 9 po uzimanju (npr. 1-0-1)."))
            .ToList();

        if (dosageErrors.Count > 0)
            throw new ValidationException(dosageErrors);

        if (request.TherapyRequestId is not null)
        {
            var therapyRequest = await db.TherapyRequests
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.TherapyRequestId
                                                    && x.DoctorId == currentUser.UserId
                                                    && x.PatientId == request.PatientId, ct);

            if (therapyRequest == null)
                throw new MarketNotFoundException($"Zahtjev sa Id-om {request.TherapyRequestId} ne postoji.");

            if (therapyRequest.Status != TherapyRequestStatus.Approved)
                throw new MarketConflictException("Terapija se može propisati samo iz prihvaćenog zahtjeva.");

            if (await db.Therapies.AnyAsync(x => x.TherapyRequestId == request.TherapyRequestId, ct))
                throw new MarketConflictException("Iz ovog zahtjeva je terapija već propisana.");
        }

        var therapy = new TherapyEntity
        {
            PatientId = request.PatientId,
            DoctorId = currentUser.UserId!.Value,
            TherapyRequestId = request.TherapyRequestId,
            SpecialistFindingId = request.SpecialistFindingId,
            DiagnosisCode = request.DiagnosisCode.Trim().ToUpperInvariant(),
            Diagnosis = request.Diagnosis.Trim(),
            StartDate = request.StartDate,
            DurationDays = request.DurationDays,
            QrCode = Guid.NewGuid(),
            Items = request.Items.Select(l => new TherapyItemEntity
            {
                MedicineId = l.MedicineId,
                Dosage = l.Dosage,
                BoxesNeeded = BoxCalculator.Calculate(
                    l.Dosage, request.DurationDays, medicines[l.MedicineId].PackageSize, medicines[l.MedicineId].UnitsPerPiece),
                Instructions = l.Instructions?.Trim(),
            }).ToList(),
        };
        db.Therapies.Add(therapy);

        // Pacijent bez naloga nema kome stići obavijest
        if (patient.UserId is not null)
        {
            db.Notifications.Add(new NotificationEntity
            {
                UserId = patient.UserId.Value,
                Type = NotificationType.TherapyPrescribed,
                Subject = therapy.Diagnosis
            });
        }

        // Terapija i obavijest idu u istoj transakciji: snimi se oboje ili ništa
        await db.SaveChangesAsync(ct);

        return therapy.Id;
    }
}