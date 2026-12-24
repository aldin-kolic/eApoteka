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
    [InlineData("12-0-20")]
    [InlineData("0-0-99")]
    [InlineData("1-0-1")]
    public void IsValid_ValidUnits_ReturnsTrue(string dosage)
    {
        Assert.True(Dosage.IsValid(dosage, inUnits: true));
    }

    [Theory]
    [InlineData("100-0-0")]   // najviše 99 jedinica po uzimanju
    [InlineData("05-0-0")]    // vodeća nula
    [InlineData("00-0-0")]
    [InlineData("0-0-0")]
    [InlineData("12-20")]
    [InlineData("12--20")]
    [InlineData("a2-0-0")]
    public void IsValid_InvalidUnits_ReturnsFalse(string dosage)
    {
        Assert.False(Dosage.IsValid(dosage, inUnits: true));
    }

    [Theory]
    [InlineData("12-0-20", 32)]
    [InlineData("1-0-1", 2)]
    [InlineData("2-1-2", 5)]
    [InlineData("0-0-1", 1)]
    [InlineData("9-9-9", 27)]
    public void DailyDose_ValidDosage_ReturnsSum(string dosage, int expected)
    {
        Assert.Equal(expected, Dosage.DailyDose(dosage));
    }
}
