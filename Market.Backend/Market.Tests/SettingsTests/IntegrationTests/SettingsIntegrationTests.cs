using Market.Application.Modules.Settings.AppSettings.Queries.Get;
using Market.Application.Modules.Settings.Pharmacy.Queries.Get;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SettingsTests.IntegrationTests;

/// <summary>
/// Podaci o apoteci (GET javno, PUT admin) i postavke aplikacije (samo admin).
/// Testovi dijele istu InMemory bazu, a apoteka i postavke su JEDAN red (Id = 1):
/// test koji ih mijenja na kraju vraca staro stanje, a ostali testovi ne ocekuju tacne vrijednosti.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class SettingsIntegrationTests
{
    private const string DoctorEmail = "doctor1@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";

    private readonly CustomWebApplicationFactory<Program> _factory;

    public SettingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> AdminClientAsync() => _factory.GetAuthenticatedClientAsync();

    private Task<HttpClient> DoctorClientAsync() => _factory.GetAuthenticatedClientAsync(DoctorEmail, DoctorPassword);

    private static object PharmacyRequest(GetPharmacyQueryDto p, string? name = null, string? email = null) => new
    {
        Name = name ?? p.Name,
        p.Address,
        p.City,
        p.Phone,
        Email = email ?? p.Email,
        p.WorkingHours
    };

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        return error!.Message;
    }

    // ---------------------------------------------------------------- Apoteka

    [Fact]
    public async Task GetPharmacy_Anonymous_ReturnsSeededPharmacy()
    {
        // Arrange: klijent bez tokena (pocetna stranica, PDF-ovi)
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/Pharmacy");

        // Assert: naziv se ne provjerava jer ga drugi test privremeno mijenja
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var pharmacy = await response.Content.ReadFromJsonAsync<GetPharmacyQueryDto>();
        Assert.NotNull(pharmacy);
        Assert.Equal(1, pharmacy.Id);
        Assert.False(string.IsNullOrWhiteSpace(pharmacy.Name));
    }

    [Fact]
    public async Task UpdatePharmacy_AsAdmin_ChangesData()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var original = (await admin.GetFromJsonAsync<GetPharmacyQueryDto>("/Pharmacy"))!;

        try
        {
            // Act: razmaci oko naziva i prazno radno vrijeme
            var response = await admin.PutAsJsonAsync("/Pharmacy", new
            {
                Name = "  Apoteka Test  ",
                original.Address,
                original.City,
                Phone = "+387 33 111 222",
                original.Email,
                WorkingHours = "   "
            });

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var changed = (await admin.GetFromJsonAsync<GetPharmacyQueryDto>("/Pharmacy"))!;
            Assert.Equal("Apoteka Test", changed.Name);          // Trim
            Assert.Equal("+387 33 111 222", changed.Phone);
            Assert.Null(changed.WorkingHours);                    // "" -> null
        }
        finally
        {
            // vrati staro stanje za ostale testove
            await admin.PutAsJsonAsync("/Pharmacy", PharmacyRequest(original));
        }
    }

    [Fact]
    public async Task UpdatePharmacy_AsDoctor_ReturnsForbidden()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var original = (await admin.GetFromJsonAsync<GetPharmacyQueryDto>("/Pharmacy"))!;
        var doctor = await DoctorClientAsync();

        // Act
        var response = await doctor.PutAsJsonAsync("/Pharmacy", PharmacyRequest(original, name: "Doktorova apoteka"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePharmacy_Anonymous_ReturnsUnauthorized()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var original = (await admin.GetFromJsonAsync<GetPharmacyQueryDto>("/Pharmacy"))!;

        // Act
        var response = await _factory.CreateClient().PutAsJsonAsync("/Pharmacy", PharmacyRequest(original));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePharmacy_InvalidEmail_ReturnsBadRequest()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var original = (await admin.GetFromJsonAsync<GetPharmacyQueryDto>("/Pharmacy"))!;

        // Act
        var response = await admin.PutAsJsonAsync("/Pharmacy", PharmacyRequest(original, email: "nije-email"));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Email nije ispravan.", await ReadErrorMessageAsync(response));
    }

    // ---------------------------------------------------------------- Postavke

    [Fact]
    public async Task GetSettings_AsAdmin_ReturnsValidSettings()
    {
        // Arrange
        var admin = await AdminClientAsync();

        // Act
        var response = await admin.GetAsync("/Settings");

        // Assert: opsezi umjesto tacnih vrijednosti (drugi test ih privremeno mijenja)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var settings = await response.Content.ReadFromJsonAsync<GetAppSettingsQueryDto>();
        Assert.NotNull(settings);
        Assert.InRange(settings.ExpiryWarningDays, 1, 365);
        Assert.InRange(settings.DefaultMinStockLevel, 0, 10000);
    }

    [Fact]
    public async Task GetSettings_AsDoctor_ReturnsForbidden()
    {
        // Arrange
        var doctor = await DoctorClientAsync();

        // Act
        var response = await doctor.GetAsync("/Settings");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateSettings_AsAdmin_ChangesData()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var original = (await admin.GetFromJsonAsync<GetAppSettingsQueryDto>("/Settings"))!;

        try
        {
            // Act: 0 je dozvoljena minimalna zaliha (granica opsega)
            var response = await admin.PutAsJsonAsync("/Settings", new { ExpiryWarningDays = 45, DefaultMinStockLevel = 0 });

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var changed = (await admin.GetFromJsonAsync<GetAppSettingsQueryDto>("/Settings"))!;
            Assert.Equal(45, changed.ExpiryWarningDays);
            Assert.Equal(0, changed.DefaultMinStockLevel);
        }
        finally
        {
            await admin.PutAsJsonAsync("/Settings", new { original.ExpiryWarningDays, original.DefaultMinStockLevel });
        }
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(366, 10)]
    [InlineData(30, -1)]
    [InlineData(30, 10001)]
    public async Task UpdateSettings_OutOfRange_ReturnsBadRequest(int expiryWarningDays, int defaultMinStockLevel)
    {
        // Arrange
        var admin = await AdminClientAsync();

        // Act
        var response = await admin.PutAsJsonAsync("/Settings", new { ExpiryWarningDays = expiryWarningDays, DefaultMinStockLevel = defaultMinStockLevel });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
