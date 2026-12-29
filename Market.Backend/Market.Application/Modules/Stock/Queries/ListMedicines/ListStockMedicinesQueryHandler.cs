using Market.Application.Modules.Dispensings;

namespace Market.Application.Modules.Stock.Queries.ListMedicines;

public sealed class ListStockMedicinesQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<ListStockMedicinesQuery, PageResult<ListStockMedicinesQueryDto>>
{
    public async Task<PageResult<ListStockMedicinesQueryDto>> Handle(ListStockMedicinesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        var warningDays = await ctx.AppSettings
            .AsNoTracking()
            .Select(x => (int?)x.ExpiryWarningDays)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new MarketNotFoundException("Postavke aplikacije nisu podesene.");

        var expiringUntil = today.AddDays(warningDays);

        // Krecemo od lijekova (ne od serija) da u listi budu i lijekovi bez ijedne serije
        var medicines = ctx.Medicines.AsNoTracking();

        // Jedan lijek (frontend po Id-u iz URL-a ucita naziv za polje "Lijek")
        if (request.MedicineId.HasValue)
            medicines = medicines.Where(x => x.Id == request.MedicineId.Value);

        if (request.IsOnList.HasValue)
            medicines = medicines.Where(x => x.IsOnList == request.IsOnList.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLower();
            medicines = medicines.Where(x => x.Name.ToLower().Contains(s) || x.AtcCode.ToLower().Contains(s));
        }

        // Prvo izracunamo stanje svakog lijeka, pa onda po njemu filtriramo i sortiramo
        var q = medicines.Select(x => new
        {
            x.Id,
            x.Name,
            x.Form,
            x.AtcCode,
            x.MinStockLevel,
            x.IsOnList,
            x.Price,
            x.ParticipationAmount,

            // Zbir kolicina neisteklih serija (samo ovo se smije izdati)
            TotalAvailable = x.StockBatches
                .Where(b => b.ExpiryDate >= today)
                .Sum(b => b.QuantityAvailable),

            // Zbir kolicina isteklih serija
            ExpiredQuantity = x.StockBatches
                .Where(b => b.ExpiryDate < today)
                .Sum(b => b.QuantityAvailable),

            // Najblizi rok neistekle serije koje jos ima na stanju (null ako takve nema)
            NearestExpiry = x.StockBatches
                .Where(b => b.ExpiryDate >= today && b.QuantityAvailable > 0)
                .Min(b => (DateOnly?)b.ExpiryDate)
        });

        if (request.OnlyBelowMinimum)
            q = q.Where(x => x.TotalAvailable < x.MinStockLevel);

        // Lijekovi bez roka (nema serija) idu na kraj kad se sortira po roku
        var sorted = request.SortBy?.ToLower() switch
        {
            "totalavailable" => request.SortDescending ? q.OrderByDescending(x => x.TotalAvailable) : q.OrderBy(x => x.TotalAvailable),
            "nearestexpiry" => request.SortDescending
                ? q.OrderBy(x => x.NearestExpiry == null).ThenByDescending(x => x.NearestExpiry)
                : q.OrderBy(x => x.NearestExpiry == null).ThenBy(x => x.NearestExpiry),
            _ => request.SortDescending ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name)
        };

        var projectedQuery = sorted
            .ThenBy(x => x.Id)
            .Select(x => new ListStockMedicinesQueryDto
            {
                MedicineId = x.Id,
                Name = x.Name,
                Form = x.Form,
                AtcCode = x.AtcCode,
                MinStockLevel = x.MinStockLevel,
                TotalAvailable = x.TotalAvailable,
                ExpiredQuantity = x.ExpiredQuantity,
                BelowMinimum = x.TotalAvailable < x.MinStockLevel,
                NearestExpiry = x.NearestExpiry,
                IsExpiringSoon = x.NearestExpiry != null && x.NearestExpiry <= expiringUntil,
                IsOnList = x.IsOnList,
                UnitPrice = x.Price,
                PatientPaysPerBox = PriceCalculator.Calculate(x.IsOnList, x.Price, x.ParticipationAmount, 1).PatientPays
            });

        return await PageResult<ListStockMedicinesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
