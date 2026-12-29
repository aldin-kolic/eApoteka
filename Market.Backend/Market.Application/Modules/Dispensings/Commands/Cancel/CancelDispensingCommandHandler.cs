using Market.Domain.Entities.Dispensings;
using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.Dispensings.Commands.Cancel;

public sealed class CancelDispensingCommandHandler(IAppDbContext db, IAppCurrentUser currentUser, TimeProvider timeProvider)
    : IRequestHandler<CancelDispensingCommand, Unit>
{
    public async Task<Unit> Handle(CancelDispensingCommand request, CancellationToken ct)
    {
        var dispensing = await db.Dispensings
            .Include(x => x.Items).ThenInclude(x => x.StockBatch)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (dispensing is null)
            throw new MarketNotFoundException($"Izdavanje sa Id-om {request.Id} ne postoji.");

        if (dispensing.Status != DispensingStatus.Completed)
            throw new MarketConflictException("Izdavanje je već stornirano.");

        dispensing.Status = DispensingStatus.Cancelled;
        dispensing.CancelledAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        dispensing.CancelledById = currentUser.UserId!.Value;
        dispensing.CancellationReason = request.Reason.Trim();

        // Stavka zna svoju seriju, pa se kutije vraćaju tačno tamo odakle su uzete (i ako je seriji u međuvremenu
        // istekao rok: tada su opet na stanju, ali ih FEFO ne izdaje).
        // Preostale kutije terapije se ne diraju: računaju se iz izdavanja koja nisu stornirana.
        foreach (var item in dispensing.Items)
            item.StockBatch.QuantityAvailable += item.Quantity;

        // Izdavanje od 0 KM nema uplatu, pa ni povrat
        if (dispensing.Payment is { } payment)
        {
            // Prepisano sa uplate, bez konvertora: po današnjem kursu bi pacijent mogao dobiti drugi iznos od uplaćenog
            payment.Refund = new RefundEntity
            {
                CurrencyId = payment.CurrencyId,
                Amount = payment.Amount,
                AmountInBam = payment.AmountInBam,
                ExchangeRate = payment.ExchangeRate
            };
        }

        try
        {
            // Jedan SaveChanges = jedna transakcija: status, lager i povrat novca se snime zajedno ili nikako
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Drugi farmaceut je stornirao isto izdavanje ili je baš tada mijenjao istu seriju
            throw new MarketConflictException("Podaci su se u međuvremenu promijenili. Osvježite podatke i pokušajte ponovo.");
        }

        return Unit.Value;
    }
}
