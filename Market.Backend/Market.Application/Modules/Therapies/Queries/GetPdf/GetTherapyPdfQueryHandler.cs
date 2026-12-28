namespace Market.Application.Modules.Therapies.Queries.GetPdf;

public sealed class GetTherapyPdfQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, ITherapyPdfGenerator pdfGenerator)
    : IRequestHandler<GetTherapyPdfQuery, byte[]>
{
    public async Task<byte[]> Handle(GetTherapyPdfQuery request, CancellationToken cancellationToken)
    {
        // IgnoreQueryFilters: lijek ili doktor obrisan poslije propisivanja mora ostati u PDF-u.
        // Isključuje filter za SVE tabele u upitu, pa se IsDeleted za terapiju, pacijenta i stavke provjerava ručno.
        var therapy = await ctx.Therapies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted && !x.Patient.IsDeleted)
            .Where(x => x.Patient.DoctorId == currentUser.UserId || x.Patient.UserId == currentUser.UserId)
            .Select(x => new TherapyPdfTherapy
            {
                Id = x.Id,
                PatientName = x.Patient.FirstName + " " + x.Patient.LastName,
                PatientDateOfBirth = x.Patient.DateOfBirth,
                DoctorName = x.Doctor.Firstname + " " + x.Doctor.Lastname,
                DiagnosisCode = x.DiagnosisCode,
                Diagnosis = x.Diagnosis,
                StartDate = x.StartDate,
                // Prvi dan se broji, zato -1 (1 dan = počinje i završava isti dan)
                EndDate = x.StartDate.AddDays(x.DurationDays - 1),
                DurationDays = x.DurationDays,
                Items = x.Items
                    .Where(i => !i.IsDeleted)
                    .OrderBy(i => i.Id)
                    .Select(i => new TherapyPdfItem
                    {
                        MedicineName = i.Medicine.Name,
                        MedicineForm = i.Medicine.Form,
                        Dosage = i.Dosage,
                        IsDosedInUnits = i.Medicine.UnitsPerPiece != null,
                        BoxesNeeded = i.BoxesNeeded,
                        Instructions = i.Instructions
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Ista poruka za tuđu i nepostojeću terapiju, da se ne otkrije da tuđa postoji
        if (therapy is null)
            throw new MarketNotFoundException($"Terapija sa Id-om {request.Id} ne postoji.");

        var pharmacy = await ctx.Pharmacies
            .AsNoTracking()
            .Select(x => new TherapyPdfPharmacy
            {
                Name = x.Name,
                Address = x.Address,
                City = x.City,
                Phone = x.Phone,
                Email = x.Email
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (pharmacy is null)
            throw new MarketNotFoundException("Podaci o apoteci nisu podešeni.");

        return pdfGenerator.Generate(new TherapyPdfData { Pharmacy = pharmacy, Therapy = therapy });
    }
}
