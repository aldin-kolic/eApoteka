using Market.Domain.Entities.Notifications;

namespace Market.Application.Modules.Stock.Commands.RunDailyCheck;

public sealed class RunDailyStockCheckCommandHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<RunDailyStockCheckCommand, int>
{
    public async Task<int> Handle(RunDailyStockCheckCommand request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);

        var warningDays = await ctx.AppSettings
            .AsNoTracking()
            .Select(x => (int?)x.ExpiryWarningDays)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Postavke aplikacije nisu podešene.");

        var expiringUntil = today.AddDays(warningDays);

        var pharmacistIds = await ctx.Users
            .Where(x => x.IsPharmacist && x.IsEnabled)
            .Select(x => x.Id)
            .ToListAsync(ct);

        // Krećemo od lijekova (ne od serija) da se jave i lijekovi bez ijedne serije
        var lowStock = await ctx.Medicines
            .AsNoTracking()
            .Where(x => x.StockBatches
                .Where(b => b.ExpiryDate >= today)
                .Sum(b => b.QuantityAvailable) < x.MinStockLevel)
            .Select(x => new
            {
                x.Id,
                x.Name,
                LastBatchAtUtc = x.StockBatches.Max(b => (DateTime?)b.CreatedAtUtc)
            })
            .ToListAsync(ct);

        // I ovdje od lijekova, da serije obrisanog lijeka ne uđu u rezultat
        var expiringBatches = await ctx.Medicines
            .AsNoTracking()
            .SelectMany(x => x.StockBatches
                .Where(b => b.QuantityAvailable > 0 && b.ExpiryDate >= today && b.ExpiryDate <= expiringUntil)
                .Select(b => new { b.Id, MedicineId = x.Id, x.Name }))
            .ToListAsync(ct);

        // Već javljeno se gleda po farmaceutu: novi farmaceut dobije i ono što su ostali ranije dobili
        var lastLowStockAtUtc = await ctx.Notifications
            .Where(x => x.Type == NotificationType.LowStock && x.MedicineId != null)
            .GroupBy(x => new { x.UserId, MedicineId = x.MedicineId!.Value })
            .Select(g => new { g.Key.UserId, g.Key.MedicineId, AtUtc = g.Max(x => x.CreatedAtUtc) })
            .ToDictionaryAsync(x => (x.UserId, x.MedicineId), x => x.AtUtc, ct);

        var reportedBatches = (await ctx.Notifications
            .Where(x => x.Type == NotificationType.BatchExpiring && x.StockBatchId != null)
            .Select(x => new { x.UserId, StockBatchId = x.StockBatchId!.Value })
            .ToListAsync(ct))
            .Select(x => (x.UserId, x.StockBatchId))
            .ToHashSet();

        var notifications = new List<NotificationEntity>();

        foreach (var userId in pharmacistIds)
        {
            foreach (var medicine in lowStock)
            {
                // Isti manjak se ne javlja svako jutro, nego ponovo tek kad je u međuvremenu stigla nova serija
                if (lastLowStockAtUtc.TryGetValue((userId, medicine.Id), out var reportedAtUtc)
                    && !(medicine.LastBatchAtUtc > reportedAtUtc))
                    continue;

                notifications.Add(new NotificationEntity
                {
                    UserId = userId,
                    Type = NotificationType.LowStock,
                    Subject = medicine.Name,
                    MedicineId = medicine.Id
                });
            }

            foreach (var batch in expiringBatches)
            {
                if (reportedBatches.Contains((userId, batch.Id)))
                    continue;

                notifications.Add(new NotificationEntity
                {
                    UserId = userId,
                    Type = NotificationType.BatchExpiring,
                    Subject = batch.Name,
                    MedicineId = batch.MedicineId,
                    StockBatchId = batch.Id
                });
            }
        }

        ctx.Notifications.AddRange(notifications);
        await ctx.SaveChangesAsync(ct);

        return notifications.Count;
    }
}
