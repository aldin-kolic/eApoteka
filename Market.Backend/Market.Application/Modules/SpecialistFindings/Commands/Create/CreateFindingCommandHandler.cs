using FluentValidation.Results;
using Market.Domain.Entities.Patients;

namespace Market.Application.Modules.SpecialistFindings.Commands.Create;

public sealed class CreateFindingCommandHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<CreateFindingCommand, int>
{
    public async Task<int> Handle(CreateFindingCommand request, CancellationToken ct)
    {
        // Samo svoj pacijent; tudji i nepostojeci -> 404. Treba nam samo datum rodjenja.
        var dateOfBirth = await db.Patients
            .Where(x => x.Id == request.PatientId && x.DoctorId == currentUser.UserId)
            .Select(x => (DateOnly?)x.DateOfBirth)
            .FirstOrDefaultAsync(ct);

        if (dateOfBirth == null)
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.PatientId} ne postoji.");

        // Ovo treba podatak iz baze, pa ne moze u validator; greska ide na polje
        // findingDate da je frontend (applyServerErrors) prikaze ispod datuma
        if (request.FindingDate < dateOfBirth.Value)
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(CreateFindingCommand.FindingDate), "Datum nalaza ne može biti prije datuma rođenja pacijenta.")]);
        }

        var finding = new SpecialistFindingEntity
        {
            PatientId = request.PatientId,
            FindingDate = request.FindingDate,
            SpecialistName = request.SpecialistName.Trim(),
            Specialty = request.Specialty.Trim(),
            DiagnosisCode = request.DiagnosisCode.Trim().ToUpperInvariant(),
            Diagnosis = request.Diagnosis.Trim(),
            Description = request.Description.Trim(),
        };
        db.SpecialistFindings.Add(finding);
        await db.SaveChangesAsync(ct);

        return finding.Id;
    }
}
