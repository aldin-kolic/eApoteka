using Market.Application.Modules.Dispensings;

namespace Market.Application.Modules.Therapies.Queries.Lookup;

public sealed class LookupTherapiesQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<LookupTherapiesQuery, LookupTherapiesQueryDto>
{
    public async Task<LookupTherapiesQueryDto> Handle(LookupTherapiesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);
        var code = request.Code.Trim();

        // Validator je već propustio samo GUID ili ispravan JMBG: ako nije GUID, onda je JMBG
        var isQrCode = Guid.TryParse(code, out var qrCode);

        var patientQuery = isQrCode
            ? ctx.Therapies.Where(x => x.QrCode == qrCode).Select(x => x.Patient)
            : ctx.Patients.Where(x => x.Jmbg == code);

        var patient = await patientQuery
            .AsNoTracking()
            .Select(x => new LookupTherapiesQueryPatientDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Kod se ne piše u poruku: poruke greške završe u logu, a kod može biti JMBG
        if (patient is null)
            throw new MarketNotFoundException("Nema pacijenta ni terapije za uneseni kod.");

        // IgnoreQueryFilters: lijek ili doktor obrisan poslije propisivanja mora ostati u terapiji.
        // Isključuje filter za SVE tabele u upitu, pa se IsDeleted za terapiju i stavke provjerava ručno.
        var therapiesQuery = ctx.Therapies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.PatientId == patient.Id && !x.IsDeleted);

        // QR je dat za jednu terapiju, pa se vraća samo ona (i završena, da farmaceut vidi zašto se ne izdaje).
        // Po JMBG-u se vraćaju sve koje još nisu završile.
        therapiesQuery = isQrCode
            ? therapiesQuery.Where(x => x.QrCode == qrCode)
            : therapiesQuery.Where(x => x.StartDate.AddDays(x.DurationDays - 1) >= today);

        var therapies = await therapiesQuery
            .OrderBy(x => x.StartDate)
            .ThenBy(x => x.Id)
            .Select(x => new LookupTherapiesQueryTherapyDto
            {
                Id = x.Id,
                DoctorName = x.Doctor.Firstname + " " + x.Doctor.Lastname,
                StartDate = x.StartDate,
                // Prvi dan se broji, zato -1 (1 dan = počinje i završava isti dan)
                EndDate = x.StartDate.AddDays(x.DurationDays - 1),
                DurationDays = x.DurationDays,
                IsActive = x.StartDate <= today && x.StartDate.AddDays(x.DurationDays - 1) >= today,
                Items = x.Items
                    .Where(i => !i.IsDeleted)
                    .OrderBy(i => i.Id)
                    .Select(i => new LookupTherapiesQueryItemDto
                    {
                        Id = i.Id,
                        MedicineId = i.MedicineId,
                        MedicineName = i.Medicine.Name,
                        MedicineForm = i.Medicine.Form,
                        Dosage = i.Dosage,
                        IsDosedInUnits = i.Medicine.UnitsPerPiece != null,
                        BoxesNeeded = i.BoxesNeeded,
                        // Lijek obrisan iz šifarnika se ne može izdati, pa mu je stanje 0
                        AvailableQuantity = i.Medicine.StockBatches
                            .Where(b => !b.IsDeleted && !i.Medicine.IsDeleted && b.ExpiryDate >= today)
                            .Sum(b => b.QuantityAvailable),
                        IsOnList = i.Medicine.IsOnList,
                        UnitPrice = i.Medicine.Price,
                        PatientPaysPerBox = PriceCalculator.Calculate(
                            i.Medicine.IsOnList, i.Medicine.Price, i.Medicine.ParticipationAmount, 1).PatientPays,
                        PackageSize = i.Medicine.PackageSize,
                        Instructions = i.Instructions
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var statuses = await ctx.GetPickupStatusesAsync(therapies.Select(x => x.Id).ToList(), timeProvider, cancellationToken);
        foreach (var item in therapies.SelectMany(x => x.Items))
        {
            var status = statuses[item.Id];
            item.BoxesRemaining = status.Remaining;
            item.BoxesAllowedNow = status.AllowedNow;
            item.NextPickupDate = status.NextDate;
        }

        return new LookupTherapiesQueryDto { Patient = patient, Therapies = therapies };
    }
}
