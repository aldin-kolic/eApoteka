using Market.Application.Modules.Therapies;

namespace Market.Tests.TherapyTests.UnitTests;

public class BoxCalculatorUnitTests
{
    [Theory]
    [InlineData("1-0-1", 90, 30, 6)]   // primjer iz issuea: 180 tableta / 30
    [InlineData("1-0-0", 30, 30, 1)]   // tačno jedna kutija
    [InlineData("1-0-0", 31, 30, 2)]   // jedna tableta više -> još jedna kutija
    [InlineData("1-0-1", 90, 28, 7)]   // 180 / 28 = 6,43
    [InlineData("1-0-0", 1, 30, 1)]    // i jedna tableta traži cijelu kutiju
    [InlineData("9-9-9", 90, 1, 2430)] // najveća moguća količina
    public void Calculate_Pieces_RoundsUpToWholeBoxes(string dosage, int days, int packageSize, int expected)
    {
        Assert.Equal(expected, BoxCalculator.Calculate(dosage, days, packageSize));
    }

    [Theory]
    [InlineData("10-0-10", 30, 5, 300, 1)]  // 600 j. = 2 pena, ali kutija od 5 se ne otvara
    [InlineData("0-0-50", 30, 5, 300, 1)]   // 1500 j. = tačno 5 penova
    [InlineData("0-0-51", 30, 5, 300, 2)]   // 1530 j. = 6 penova
    [InlineData("12-0-20", 90, 5, 300, 2)]  // 2880 j. = 10 penova
    [InlineData("0-0-20", 90, 3, 450, 2)]   // Toujeo: 1800 j. = 4 pena, kutija od 3
    [InlineData("0-0-1", 1, 5, 300, 1)]
    public void Calculate_Units_RoundsPensThenBoxes(string dosage, int days, int packageSize, int unitsPerPiece, int expected)
    {
        Assert.Equal(expected, BoxCalculator.Calculate(dosage, days, packageSize, unitsPerPiece));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    public void Calculate_DurationOutOfRange_Throws(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BoxCalculator.Calculate("1-0-1", days, 30));
    }

    [Theory]
    [InlineData("1-1", null)]
    [InlineData("0-0-0", null)]
    [InlineData("12-0-20", null)]  // jedinice, a lijek se dozira u komadima
    [InlineData("100-0-0", 300)]
    public void Calculate_InvalidDosage_Throws(string dosage, int? unitsPerPiece)
    {
        Assert.Throws<ArgumentException>(() => BoxCalculator.Calculate(dosage, 30, 30, unitsPerPiece));
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(5, 0)]
    public void Calculate_InvalidPackage_Throws(int packageSize, int? unitsPerPiece)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BoxCalculator.Calculate("1-0-1", 30, packageSize, unitsPerPiece));
    }
}
