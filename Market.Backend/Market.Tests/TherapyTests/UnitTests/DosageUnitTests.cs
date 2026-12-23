using Market.Domain.Entities.Therapies;

namespace Market.Tests.TherapyTests.UnitTests;

public class DosageUnitTests
{
    [Theory]
    [InlineData("1-0-1")]
    [InlineData("0-0-1")]     // dovoljan je jedan dio veći od 0
    [InlineData("9-9-9")]
    public void IsValid_ValidDosage_ReturnsTrue(string dosage)
    {
        Assert.True(Dosage.IsValid(dosage));
    }

    [Theory]
    [InlineData(null)]        // nema vrijednosti
    [InlineData("")]          // prazno
    [InlineData("0-0-0")]     // nijedna tableta
    [InlineData("1-1")]       // 2 dijela
    [InlineData("1-0-1-0")]   // 4 dijela
    [InlineData("1--1")]      // prazan srednji dio
    [InlineData("a-0-1")]     // slovo
    [InlineData("10-0-1")]    // dvocifren broj
    [InlineData("0,5-0-1")]   // pola tablete nije dozvoljeno
    [InlineData("1 - 0 - 1")] // razmaci
    [InlineData("1/0/1")]     // pogrešan znak
    public void IsValid_InvalidDosage_ReturnsFalse(string? dosage)
    {
        Assert.False(Dosage.IsValid(dosage));
    }

    [Theory]
    [InlineData("1-0-1", 2)]
    [InlineData("2-1-2", 5)]
    [InlineData("0-0-1", 1)]
    [InlineData("9-9-9", 27)]
    public void DailyDose_ValidDosage_ReturnsSum(string dosage, int expected)
    {
        Assert.Equal(expected, Dosage.DailyDose(dosage));
    }
}
