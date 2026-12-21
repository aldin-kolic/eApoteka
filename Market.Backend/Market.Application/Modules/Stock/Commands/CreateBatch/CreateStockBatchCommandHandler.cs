using Market.Domain.Entities.Medicines;

namespace Market.Application.Modules.Stock.Commands.CreateBatch;

public sealed class CreateStockBatchCommandHandler(IAppDbContext db) : IRequestHandler<CreateStockBatchCommand, int>
{
    public async Task<int> Handle(CreateStockBatchCommand request, CancellationToken ct)
    {
        if (!await db.Medicines.AnyAsync(x => x.Id == request.MedicineId, ct))
        {
            throw new MarketNotFoundException($"Lijek sa Id-om {request.MedicineId} ne postoji.");
        }

        // Prvo normalizacija, pa provjera duplikata: " mk26-1201 " i "MK26-1201" su ista serija
        var batchNumber = request.BatchNumber.Trim().ToUpperInvariant();

        // Ista oznaka je dozvoljena za drugi lijek (svaki proizvodjac ima svoje oznake)
        if (await db.StockBatches.AnyAsync(x => x.MedicineId == request.MedicineId && x.BatchNumber == batchNumber, ct))
        {
            throw new MarketConflictException($"Serija {batchNumber} za ovaj lijek već postoji.");
        }

        var batch = new StockBatchEntity
        {
            MedicineId = request.MedicineId,
            BatchNumber = batchNumber,
            ExpiryDate = request.ExpiryDate,
            QuantityReceived = request.Quantity,
            QuantityAvailable = request.Quantity,
        };
        db.StockBatches.Add(batch);
        await db.SaveChangesAsync(ct);

        return batch.Id;
    }
}
