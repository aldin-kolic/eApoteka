using Market.Application.Modules.Therapies;
using Market.Domain.Entities.Dispensings;

namespace Market.Application.Modules.Dispensings.Commands.Create;

public sealed class CreateDispensingCommandHandler(IAppDbContext db, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<CreateDispensingCommand, int>
{
    /// <summary>Jedan lijek koji treba izdati, bez obzira da li je iz terapije ili van liste.</summary>
    private sealed record Line(int MedicineId, string MedicineName, int Quantity, int? TherapyItemId);

    public async Task<int> Handle(CreateDispensingCommand request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        if (!await db.Patients.AnyAsync(x => x.Id == request.PatientId, ct))
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.PatientId} ne postoji.");

        var therapyLines = await GetTherapyLinesAsync(request, today, ct);
        var offListLines = await GetOffListLinesAsync(request, ct);
        var lines = therapyLines.Concat(offListLines).ToList();

        // Serije se čitaju PRIJE nego što se provjeri koliko je već izdato. Ako u međuvremenu drugi farmaceut izda
        // isti lijek, ove serije su zastarjele, pa ga RowVersion otkrije pri snimanju. Obrnutim redoslijedom
        // serije bi bile svježe, a stari broj izdatih kutija bi prošao neopaženo.
        var medicineIds = lines.Select(x => x.MedicineId).Distinct().ToList();
        var batches = await db.StockBatches
            .Where(x => medicineIds.Contains(x.MedicineId) && !x.Medicine.IsDeleted)
            .ToListAsync(ct);

        if (request.TherapyId is not null)
            await CheckAllowedAsync(request.TherapyId.Value, therapyLines, ct);

        var dispensing = new DispensingEntity
        {
            PatientId = request.PatientId,
            PharmacistId = currentUser.UserId!.Value,
            TherapyId = request.TherapyId,
            Status = DispensingStatus.Completed
        };

        var notEnough = new List<string>();
        foreach (var line in lines)
        {
            var allocations = FefoAllocator.Allocate(batches.Where(x => x.MedicineId == line.MedicineId), line.Quantity, today);
            if (allocations is null)
            {
                notEnough.Add(line.MedicineName);
                continue;
            }

            foreach (var (batch, quantity) in allocations)
            {
                // Umanjuje se odmah, da isti lijek u sljedećoj liniji (terapija + van liste) ne dobije iste kutije
                batch.QuantityAvailable -= quantity;
                dispensing.Items.Add(new DispensingItemEntity
                {
                    MedicineId = line.MedicineId,
                    StockBatchId = batch.Id,
                    TherapyItemId = line.TherapyItemId,
                    Quantity = quantity,
                    // Validator ne propušta lijek van liste bez potvrde
                    PrescriptionConfirmed = line.TherapyItemId is null
                });
            }
        }

        // Sve ili ništa: izmjene serija su dosad samo u memoriji, pa se izuzetkom odbacuju
        if (notEnough.Count > 0)
            throw new MarketConflictException($"Nema dovoljno na lageru: {string.Join(", ", notEnough)}.");

        db.Dispensings.Add(dispensing);

        try
        {
            // Jedan SaveChanges = jedna transakcija: izdavanje i umanjenje svih serija se snime zajedno ili nikako
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new MarketConflictException("Lager se u međuvremenu promijenio. Provjerite podatke i pokušajte ponovo.");
        }

        return dispensing.Id;
    }

    private async Task<List<Line>> GetTherapyLinesAsync(CreateDispensingCommand request, DateOnly today, CancellationToken ct)
    {
        if (request.TherapyId is null)
            return [];

        var therapy = await db.Therapies
            .AsNoTracking()
            .Where(x => x.Id == request.TherapyId && x.PatientId == request.PatientId)
            .Select(x => new { x.StartDate, x.DurationDays })
            .FirstOrDefaultAsync(ct);

        if (therapy is null)
            throw new MarketNotFoundException($"Terapija sa Id-om {request.TherapyId} ne postoji.");

        if (today < therapy.StartDate)
            throw new MarketConflictException($"Terapija još nije počela. Može se podići od {therapy.StartDate:dd.MM.yyyy}.");

        if (today >= therapy.StartDate.AddDays(therapy.DurationDays))
            throw new MarketConflictException("Terapija je završena.");

        // IgnoreQueryFilters: lijek obrisan iz šifarnika je i dalje u terapiji (izdavanje onda stane na lageru)
        var items = await db.TherapyItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.TherapyId == request.TherapyId && !x.IsDeleted)
            .Select(x => new { x.Id, x.MedicineId, x.Medicine.Name })
            .ToDictionaryAsync(x => x.Id, ct);

        if (request.TherapyItems.Any(x => !items.ContainsKey(x.TherapyItemId)))
            throw new MarketNotFoundException("Jedan ili više lijekova nije u ovoj terapiji.");

        return request.TherapyItems
            .Select(x => new Line(items[x.TherapyItemId].MedicineId, items[x.TherapyItemId].Name, x.Quantity, x.TherapyItemId))
            .ToList();
    }

    private async Task<List<Line>> GetOffListLinesAsync(CreateDispensingCommand request, CancellationToken ct)
    {
        var ids = request.OffListItems.Select(x => x.MedicineId).ToList();
        if (ids.Count == 0)
            return [];

        var medicines = await db.Medicines
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(x => new { x.Id, x.Name, x.IsOnList })
            .ToDictionaryAsync(x => x.Id, ct);

        if (medicines.Count != ids.Count)
            throw new MarketNotFoundException("Jedan ili više lijekova ne postoji.");

        var onList = medicines.Values.Where(x => x.IsOnList).Select(x => x.Name).ToList();
        if (onList.Count > 0)
            throw new MarketConflictException($"Lijek s liste se izdaje samo po terapiji: {string.Join(", ", onList)}.");

        return request.OffListItems
            .Select(x => new Line(x.MedicineId, medicines[x.MedicineId].Name, x.Quantity, TherapyItemId: null))
            .ToList();
    }

    private async Task CheckAllowedAsync(int therapyId, List<Line> lines, CancellationToken ct)
    {
        var statuses = await db.GetPickupStatusesAsync([therapyId], timeProvider, ct);

        foreach (var line in lines)
        {
            var status = statuses[line.TherapyItemId!.Value];
            if (line.Quantity <= status.AllowedNow)
                continue;

            var next = status.NextDate is null ? "" : $" Sljedeće podizanje je od {status.NextDate:dd.MM.yyyy}.";
            throw new MarketConflictException(
                $"{line.MedicineName}: najveći broj kutija za danas je {status.AllowedNow}.{next}");
        }
    }
}
