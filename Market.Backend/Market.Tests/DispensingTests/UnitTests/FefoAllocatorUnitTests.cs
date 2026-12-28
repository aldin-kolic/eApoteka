using Market.Application.Modules.Dispensings;
using Market.Domain.Entities.Medicines;

namespace Market.Tests.DispensingTests.UnitTests;

public class FefoAllocatorUnitTests
{
    private static readonly DateOnly Today = new(2026, 12, 28);

    private static StockBatchEntity Batch(int id, int expiresInDays, int available) =>
        new() { Id = id, ExpiryDate = Today.AddDays(expiresInDays), QuantityAvailable = available };

    private static (int BatchId, int Quantity)[] Allocate(int quantity, params StockBatchEntity[] batches)
    {
        var allocations = FefoAllocator.Allocate(batches, quantity, Today);
        Assert.NotNull(allocations);
        return allocations.Select(x => (x.Batch.Id, x.Quantity)).ToArray();
    }

    [Fact]
    public void TakesFromBatchThatExpiresFirst_RegardlessOfInputOrder() =>
        Assert.Equal([(2, 5)], Allocate(5, Batch(1, 300, 10), Batch(2, 60, 10), Batch(3, 120, 10)));

    [Fact]
    public void FirstBatchNotEnough_TakesRestFromNext() =>
        Assert.Equal([(2, 3), (3, 4), (1, 1)], Allocate(8, Batch(1, 300, 10), Batch(2, 60, 3), Batch(3, 120, 4)));

    [Fact]
    public void FirstBatchExactlyEnough_NextIsNotUsed() =>
        Assert.Equal([(1, 3)], Allocate(3, Batch(1, 60, 3), Batch(2, 120, 10)));

    [Fact]
    public void ExpiredAndEmptyBatches_AreSkipped() =>
        Assert.Equal([(3, 2)], Allocate(2, Batch(1, -1, 10), Batch(2, 30, 0), Batch(3, 60, 10)));

    [Fact]
    public void BatchExpiringToday_IsStillUsed() =>
        Assert.Equal([(1, 2)], Allocate(2, Batch(1, 0, 10), Batch(2, 60, 10)));

    [Fact]
    public void SameExpiryDate_OlderBatchFirst() =>
        Assert.Equal([(1, 5), (2, 1)], Allocate(6, Batch(2, 60, 5), Batch(1, 60, 5)));

    [Fact]
    public void WholeStock_CanBeAllocated() =>
        Assert.Equal([(1, 5), (2, 5)], Allocate(10, Batch(1, 60, 5), Batch(2, 120, 5)));

    [Fact]
    public void NotEnough_ReturnsNull_AndDoesNotChangeBatches()
    {
        var batch = Batch(1, 60, 5);

        Assert.Null(FefoAllocator.Allocate([batch, Batch(2, -1, 100)], 6, Today));
        Assert.Equal(5, batch.QuantityAvailable);
    }

    [Fact]
    public void NoBatches_ReturnsNull() => Assert.Null(FefoAllocator.Allocate([], 1, Today));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidQuantity_Throws(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Allocate(quantity, Batch(1, 60, 5)));
}
