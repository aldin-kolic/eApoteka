using Market.Domain.Entities.Medicines;

namespace Market.Application.Modules.Dispensings;

/// <summary>Koliko kutija se uzima iz jedne serije.</summary>
public sealed record FefoAllocation(StockBatchEntity Batch, int Quantity);

/// <summary>
/// FEFO (First Expired, First Out): prvo se izdaje serija kojoj najprije ističe rok.
/// Ako ona nije dovoljna, ostatak se uzima iz sljedeće. Klasa samo računa, lager umanjuje onaj ko je pozove.
/// </summary>
public static class FefoAllocator
{
    /// <param name="batches">Serije jednog lijeka.</param>
    /// <param name="quantity">Traženi broj kutija.</param>
    /// <param name="today">Serija kojoj rok ističe danas se još smije izdati, istekla ne.</param>
    /// <returns>Serije i količine, ili null ako na lageru nema dovoljno (ne izdaje se djelimično).</returns>
    public static IReadOnlyList<FefoAllocation>? Allocate(IEnumerable<StockBatchEntity> batches, int quantity, DateOnly today)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var usable = batches
            .Where(x => x.ExpiryDate >= today && x.QuantityAvailable > 0)
            .OrderBy(x => x.ExpiryDate)
            .ThenBy(x => x.Id);

        var result = new List<FefoAllocation>();
        var missing = quantity;

        foreach (var batch in usable)
        {
            var taken = Math.Min(batch.QuantityAvailable, missing);
            result.Add(new FefoAllocation(batch, taken));
            missing -= taken;

            if (missing == 0)
                return result;
        }

        return null;
    }
}
