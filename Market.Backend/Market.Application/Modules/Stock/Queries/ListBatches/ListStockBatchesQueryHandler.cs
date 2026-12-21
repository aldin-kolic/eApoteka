namespace Market.Application.Modules.Stock.Queries.ListBatches;

public sealed class ListStockBatchesQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<ListStockBatchesQuery, PageResult<ListStockBatchesQueryDto>>
{
    public async Task<PageResult<ListStockBatchesQueryDto>> Handle(ListStockBatchesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        var warningDays = await ctx.AppSettings
            .AsNoTracking()
            .Select(x => (int?)x.ExpiryWarningDays)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new MarketNotFoundException("Postavke aplikacije nisu podesene.");

        // Zadnji dan koji se jos racuna kao "istice uskoro"
        var expiringUntil = today.AddDays(warningDays);

        var q = ctx.StockBatches.AsNoTracking();

        if (request.MedicineId.HasValue)
            q = q.Where(x => x.MedicineId == request.MedicineId.Value);

        if (request.OnlyAvailable)
            q = q.Where(x => x.QuantityAvailable > 0);

        // Serija kojoj rok istice danas jos nije istekla
        if (request.ExpiryStatus == ExpiryStatus.Expired)
            q = q.Where(x => x.ExpiryDate < today);

        if (request.ExpiryStatus == ExpiryStatus.Expiring)
            q = q.Where(x => x.ExpiryDate >= today && x.ExpiryDate <= expiringUntil);

        // Default: najraniji rok prvi (FEFO)
        var sorted = request.SortBy?.ToLower() switch
        {
            "medicinename" => request.SortDescending ? q.OrderByDescending(x => x.Medicine.Name) : q.OrderBy(x => x.Medicine.Name),
            "quantityavailable" => request.SortDescending ? q.OrderByDescending(x => x.QuantityAvailable) : q.OrderBy(x => x.QuantityAvailable),
            _ => request.SortDescending ? q.OrderByDescending(x => x.ExpiryDate) : q.OrderBy(x => x.ExpiryDate)
        };

        var projectedQuery = sorted
            .ThenBy(x => x.Id)
            .Select(x => new ListStockBatchesQueryDto
            {
                Id = x.Id,
                MedicineId = x.MedicineId,
                MedicineName = x.Medicine.Name,
                MedicineForm = x.Medicine.Form,
                BatchNumber = x.BatchNumber,
                ExpiryDate = x.ExpiryDate,
                QuantityReceived = x.QuantityReceived,
                QuantityAvailable = x.QuantityAvailable,
                IsExpired = x.ExpiryDate < today,
                IsExpiringSoon = x.ExpiryDate >= today && x.ExpiryDate <= expiringUntil
            });

        return await PageResult<ListStockBatchesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
    }
}
