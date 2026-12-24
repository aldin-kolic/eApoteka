namespace Market.Application.Modules.Therapies.Queries.List;

public sealed class ListTherapiesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<ListTherapiesQuery, PageResult<ListTherapiesQueryDto>>
{
    public async Task<PageResult<ListTherapiesQueryDto>> Handle(ListTherapiesQuery request, CancellationToken cancellationToken)
    {
        // Tuđi i nepostojeći pacijent -> 404, svoj bez terapija -> prazna lista
        var patientExists = await ctx.Patients
            .AnyAsync(x => x.Id == request.PatientId && x.DoctorId == currentUser.UserId, cancellationToken);

        if (!patientExists)
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.PatientId} ne postoji.");

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        // Najnovije prve; Id kao drugi ključ da paging bude stabilan za isti datum
        var projectedQuery = ctx.Therapies
            .AsNoTracking()
            .Where(x => x.PatientId == request.PatientId)
            .OrderByDescending(x => x.StartDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListTherapiesQueryDto
            {
                Id = x.Id,
                DiagnosisCode = x.DiagnosisCode,
                Diagnosis = x.Diagnosis,
                StartDate = x.StartDate,
                // Prvi dan se broji, zato -1 (1 dan = počinje i završava isti dan)
                EndDate = x.StartDate.AddDays(x.DurationDays - 1),
                DurationDays = x.DurationDays,
                IsActive = x.StartDate <= today && x.StartDate.AddDays(x.DurationDays - 1) >= today,
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new ListTherapiesQueryItemDto
                    {
                        MedicineId = i.MedicineId,
                        MedicineName = i.Medicine.Name,
                        MedicineForm = i.Medicine.Form,
                        Dosage = i.Dosage,
                        IsDosedInUnits = i.Medicine.UnitsPerPiece != null,
                        BoxesNeeded = i.BoxesNeeded,
                        PackageSize = i.Medicine.PackageSize,
                        Instructions = i.Instructions
                    })
                    .ToList()
            });

        return await PageResult<ListTherapiesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
