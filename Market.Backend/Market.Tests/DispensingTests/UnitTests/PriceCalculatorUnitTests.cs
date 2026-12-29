using Market.Application.Modules.Dispensings;

namespace Market.Tests.DispensingTests.UnitTests;

public class PriceCalculatorUnitTests
{
    [Fact]
    public void OnList_PatientPaysParticipation() =>
        Assert.Equal(new PriceResult(4.20m, 1.00m), PriceCalculator.Calculate(true, 4.20m, 1.00m, 1));

    [Fact]
    public void OffList_PatientPaysFullPrice() =>
        Assert.Equal(new PriceResult(16.00m, 16.00m), PriceCalculator.Calculate(false, 16.00m, null, 1));

    [Fact]
    public void ParticipationZero_PatientPaysNothing() =>
        Assert.Equal(new PriceResult(8.40m, 0m), PriceCalculator.Calculate(true, 4.20m, 0m, 2));

    [Fact]
    public void ParticipationEqualToPrice_PatientPaysFullPrice() =>
        Assert.Equal(new PriceResult(4.20m, 4.20m), PriceCalculator.Calculate(true, 4.20m, 4.20m, 1));

    [Fact]
    public void MoreBoxes_BothAmountsAreMultiplied()
    {
        Assert.Equal(new PriceResult(34.20m, 8.55m), PriceCalculator.Calculate(true, 11.40m, 2.85m, 3));
        Assert.Equal(new PriceResult(36.00m, 36.00m), PriceCalculator.Calculate(false, 12.00m, null, 3));
    }

    // Isto računanje s double daje 0.30000000000000004
    [Fact]
    public void SmallAmounts_AreExact() =>
        Assert.Equal(0.3m, PriceCalculator.Calculate(true, 1m, 0.1m, 3).PatientPays);

    [Fact]
    public void OnListWithoutParticipation_Throws() =>
        Assert.Throws<ArgumentException>(() => PriceCalculator.Calculate(true, 4.20m, null, 1));

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void InvalidPriceOrQuantity_Throws(int price, int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PriceCalculator.Calculate(false, price, null, quantity));
}
