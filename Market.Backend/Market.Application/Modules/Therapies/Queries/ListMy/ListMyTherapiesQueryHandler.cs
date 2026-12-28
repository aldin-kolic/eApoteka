namespace Market.Application.Modules.Therapies.Queries.ListMy;

public sealed class ListMyTherapiesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<ListMyTherapiesQuery, PageResult<ListMyTherapiesQueryDto>>
{
    public async Task<PageResult<ListMyTherapiesQueryDto>> Handle(ListMyTherapiesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        // Pacijent se uzima iz tokena; nalog bez kartona nema terapija -> prazna lista
        var projectedQuery = ctx.Therapies
            .AsNoTracking()
            .Where(x => x.Patient.UserId == currentUser.UserId)
            .OrderByDescending(x => x.StartDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListMyTherapiesQueryDto
            {
                Id = x.Id,
                DiagnosisCode = x.DiagnosisCode,
                Diagnosis = x.Diagnosis,
                DoctorName = x.Doctor.Firstname + " " + x.Doctor.Lastname,
                StartDate = x.StartDate,
                // Prvi dan se broji, zato -1 (1 dan = počinje i završava isti dan)
                EndDate = x.StartDate.AddDays(x.DurationDays - 1),
                DurationDays = x.DurationDays,
                IsActive = x.StartDate <= today && x.StartDate.AddDays(x.DurationDays - 1) >= today,
                QrCode = x.QrCode,
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new ListMyTherapiesQueryItemDto
                    {
                        Id = i.Id,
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

        var page = await PageResult<ListMyTherapiesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);

        var statuses = await ctx.GetPickupStatusesAsync(page.Items.Select(x => x.Id).ToList(), timeProvider, cancellationToken);
        foreach (var item in page.Items.SelectMany(x => x.Items))
        {
            var status = statuses[item.Id];
            item.BoxesRemaining = status.Remaining;
            item.BoxesAllowedNow = status.AllowedNow;
            item.NextPickupDate = status.NextDate;
        }

        return page;
    }
}
