using Market.Domain.Entities.Patients;

namespace Market.Tests.PatientTests.UnitTests;

public class JmbgUnitTests
{
    /// <summary>
    /// JMBG-ovi svih 10 seed pacijenata (DynamicDataSeeder.SeedPatientsAsync), s datumom rođenja.
    /// </summary>
    public static TheoryData<string, DateOnly> SeedPatients => new()
    {
        { "1204988185122", new DateOnly(1988, 4, 12) },  // Selma Kovačević
        { "0309975181058", new DateOnly(1975, 9, 3) },   // Haris Delić
        { "2111992155373", new DateOnly(1992, 11, 21) }, // Merima Husić
        { "0701956170239", new DateOnly(1956, 1, 7) },   // Kemal Mujić
        { "3006963176456", new DateOnly(1963, 6, 30) },  // Amela Zukić
        { "1402981192111", new DateOnly(1981, 2, 14) },  // Nedim Hadžić
        { "2510970177804", new DateOnly(1970, 10, 25) }, // Jasmina Omerović
        { "0905001173181", new DateOnly(2001, 5, 9) },   // Adnan Karić
        { "1812015179021", new DateOnly(2015, 12, 18) }, // Lejla Begić
        { "0208949110575", new DateOnly(1949, 8, 2) },   // Senad Ibrić
    };

    [Theory]
    [MemberData(nameof(SeedPatients))]
    public void IsValid_SeedPatientJmbg_ReturnsTrue(string jmbg, DateOnly _)
    {
        Assert.True(Jmbg.IsValid(jmbg));
    }

    [Theory]
    [MemberData(nameof(SeedPatients))]
    public void TryGetDateOfBirth_SeedPatientJmbg_ReturnsDateOfBirth(string jmbg, DateOnly expected)
    {
        var ok = Jmbg.TryGetDateOfBirth(jmbg, out var dateOfBirth);

        Assert.True(ok);
        Assert.Equal(expected, dateOfBirth);
    }

    [Fact]
    public void IsValid_LeapDay2000_ReturnsTrue()
    {
        // 29.02.2000. postoji (2000 je prestupna), GGG 000 -> 2000.
        Assert.True(Jmbg.IsValid("2902000170004"));
        Assert.True(Jmbg.TryGetDateOfBirth("2902000170004", out var date));
        Assert.Equal(new DateOnly(2000, 2, 29), date);
    }

    [Theory]
    [InlineData(null)]                 // nema vrijednosti
    [InlineData("")]                   // prazno
    [InlineData("120498818512")]       // 12 cifara
    [InlineData("12049881851220")]     // 14 cifara
    [InlineData("12049881A5122")]      // slovo u sredini
    [InlineData("1204988 85122")]      // razmak
    [InlineData("1204988185123")]      // pogrešna kontrolna cifra (ispravna je 2)
    [InlineData("0101990170020")]      // za ovih 12 cifara formula daje 10 - JMBG ne postoji
    [InlineData("3102990170000")]      // 31.02.1990. (kontrolna cifra tačna)
    [InlineData("2902999170006")]      // 29.02.1999. - nije prestupna (kontrolna cifra tačna)
    [InlineData("0113990170001")]      // mjesec 13
    [InlineData("0001990170000")]      // dan 00
    [InlineData("0101099170000")]      // 01.01.2099. - u budućnosti (kontrolna cifra tačna)
    public void IsValid_InvalidJmbg_ReturnsFalse(string? jmbg)
    {
        Assert.False(Jmbg.IsValid(jmbg));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("120498818512")]       // 12 cifara
    [InlineData("3102990170000")]      // 31.02.
    [InlineData("0113990170001")]      // mjesec 13
    [InlineData("0101099170000")]      // u budućnosti
    public void TryGetDateOfBirth_InvalidDate_ReturnsFalseAndDefault(string? jmbg)
    {
        var ok = Jmbg.TryGetDateOfBirth(jmbg, out var dateOfBirth);

        Assert.False(ok);
        Assert.Equal(default, dateOfBirth);
    }

    [Fact]
    public void TryGetDateOfBirth_WrongControlDigit_StillReturnsDate()
    {
        // TryGetDateOfBirth čita samo datum - kontrolnu cifru provjerava IsValid.
        var ok = Jmbg.TryGetDateOfBirth("1204988185123", out var dateOfBirth);

        Assert.True(ok);
        Assert.Equal(new DateOnly(1988, 4, 12), dateOfBirth);
    }
}
