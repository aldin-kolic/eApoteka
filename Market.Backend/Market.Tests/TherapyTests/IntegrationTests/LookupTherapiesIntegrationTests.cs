using Market.Application.Modules.Therapies.Queries.Lookup;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Therapies;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.TherapyTests.IntegrationTests;

/// <summary>Pretraga po JMBG-u ili QR kodu (POST /Therapies/lookup): samo farmaceut.</summary>
[Collection(IntegrationTestCollection.Name)]
public class LookupTherapiesIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Url = "/Therapies/lookup";

    // Ispravni JMBG-ovi kojih nema u seedu; svaki test koristi svoj
    private const string UnknownJmbg = "0101990100005";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // ---------------------------------------------------------------- Pristup

    [Fact]
    public async Task Lookup_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync(Url, new { Code = UnknownJmbg });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task Lookup_NotPharmacist_Returns403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(Url, new { Code = UnknownJmbg })).StatusCode);
    }

    // ---------------------------------------------------------------- Kod

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("0101990100007")] // pogrešna kontrolna cifra
    [InlineData("3f2504e0-4f89-11d3-9a0c")] // nepotpun GUID
    public async Task Lookup_InvalidCode_Returns400(string code)
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await PostAsync(code)).StatusCode);
    }

    [Fact]
    public async Task Lookup_UnknownJmbg_Returns404_WithoutJmbgInMessage()
    {
        var response = await PostAsync(UnknownJmbg);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.DoesNotContain(UnknownJmbg, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Lookup_UnknownQrCode_Returns404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(Guid.NewGuid().ToString())).StatusCode);
    }

    // ---------------------------------------------------------------- Podaci

    [Fact]
    public async Task Lookup_ByJmbg_ReturnsActiveAndUpcoming_WithoutFinished()
    {
        var patient = await AddPatientAsync("010199010001");
        // Završila juče, završava danas, počinje sutra
        await AddTherapyAsync(patient.Id, -10, 10);
        var active = await AddTherapyAsync(patient.Id, -9, 10);
        var upcoming = await AddTherapyAsync(patient.Id, 1, 10);

        // Razmak i novi red: tako šalju neki skeneri
        var result = await GetAsync($" {patient.Jmbg}\r\n");

        Assert.Equal(patient.Id, result.Patient.Id);
        Assert.Equal("Pretraga", result.Patient.FirstName);
        Assert.Equal(patient.DateOfBirth, result.Patient.DateOfBirth);
        Assert.Equal([active.Id, upcoming.Id], result.Therapies.Select(x => x.Id));
        Assert.Equal([true, false], result.Therapies.Select(x => x.IsActive));
        Assert.Equal(Today, result.Therapies[0].EndDate);
        var item = Assert.Single(result.Therapies[0].Items);
        Assert.Equal("1-0-0", item.Dosage);
        Assert.Equal(1, item.BoxesAllowedNow);
        Assert.Equal(1, item.BoxesRemaining);
        Assert.Null(item.NextPickupDate);
        Assert.Equal(upcoming.StartDate, Assert.Single(result.Therapies[1].Items).NextPickupDate);
    }

    [Fact]
    public async Task Lookup_ByJmbg_PatientWithoutTherapies_ReturnsEmptyList()
    {
        var patient = await AddPatientAsync("010199010002");

        var result = await GetAsync(patient.Jmbg);

        Assert.Equal(patient.Id, result.Patient.Id);
        Assert.Empty(result.Therapies);
    }

    [Fact]
    public async Task Lookup_ByQrCode_ReturnsOnlyThatTherapy_EvenFinished()
    {
        var patient = await AddPatientAsync("010199010008");
        var finished = await AddTherapyAsync(patient.Id, -10, 10);
        await AddTherapyAsync(patient.Id, 0, 10);

        var result = await GetAsync(finished.QrCode.ToString());

        Assert.Equal(patient.Id, result.Patient.Id);
        var therapy = Assert.Single(result.Therapies);
        Assert.Equal(finished.Id, therapy.Id);
        Assert.False(therapy.IsActive);
    }

    [Fact]
    public async Task Lookup_ResponseHasNoJmbgQrCodeOrDiagnosis()
    {
        var patient = await AddPatientAsync("010199010004");
        var therapy = await AddTherapyAsync(patient.Id, 0, 10);

        var json = await (await PostAsync(patient.Jmbg)).Content.ReadAsStringAsync();

        Assert.DoesNotContain(patient.Jmbg, json);
        Assert.DoesNotContain(therapy.QrCode.ToString(), json);
        Assert.DoesNotContain("Hipertenzija", json);
    }

    // ---------------------------------------------------------------- Obrisani podaci

    [Fact]
    public async Task Lookup_DeletedMedicine_StaysInTherapy()
    {
        var patient = await AddPatientAsync("010199010005");
        var medicineId = await QueryAsync(async db =>
        {
            var medicine = new MedicineEntity { Name = "Obrisan lijek", Form = "tableta", PackageSize = 30 };
            db.Medicines.Add(medicine);
            await db.SaveChangesAsync();
            return medicine.Id;
        });
        await AddTherapyAsync(patient.Id, 0, 10, medicineId);
        await DeleteAsync<MedicineEntity>(medicineId);

        var result = await GetAsync(patient.Jmbg);

        Assert.Equal("Obrisan lijek", Assert.Single(Assert.Single(result.Therapies).Items).MedicineName);
    }

    [Fact]
    public async Task Lookup_DeletedTherapy_IsNotReturned()
    {
        var patient = await AddPatientAsync("010199010006");
        var therapy = await AddTherapyAsync(patient.Id, 0, 10);
        await DeleteAsync<TherapyEntity>(therapy.Id);

        Assert.Empty((await GetAsync(patient.Jmbg)).Therapies);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(therapy.QrCode.ToString())).StatusCode);
    }

    [Fact]
    public async Task Lookup_DeletedPatient_Returns404()
    {
        var patient = await AddPatientAsync("010199010007");
        var therapy = await AddTherapyAsync(patient.Id, 0, 10);
        await DeleteAsync<PatientEntity>(patient.Id);

        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(patient.Jmbg)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(therapy.QrCode.ToString())).StatusCode);
    }

    // ---------------------------------------------------------------- Pomoćne metode

    private async Task<HttpResponseMessage> PostAsync(string code)
    {
        var client = await factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword);
        return await client.PostAsJsonAsync(Url, new { Code = code });
    }

    private async Task<LookupTherapiesQueryDto> GetAsync(string code)
    {
        var response = await PostAsync(code);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LookupTherapiesQueryDto>())!;
    }

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private Task<int> DeleteAsync<T>(int id) where T : class => QueryAsync(async db =>
    {
        db.Remove((await db.FindAsync<T>(id))!);
        return await db.SaveChangesAsync();
    });

    /// <summary>Kontrolna cifra se traži probom, da se formula iz klase Jmbg ne ponavlja u testu.</summary>
    private static string CompleteJmbg(string first12) =>
        Enumerable.Range(0, 10).Select(digit => first12 + digit).Single(Jmbg.IsValid);

    private Task<PatientEntity> AddPatientAsync(string first12) => QueryAsync(async db =>
    {
        var patient = new PatientEntity
        {
            Jmbg = CompleteJmbg(first12),
            FirstName = "Pretraga",
            LastName = "Terapija",
            DateOfBirth = new DateOnly(1990, 1, 1),
            // Namjerno ne doktor iz seeda, da se ne promijene liste pacijenata u drugim testovima
            DoctorId = await db.Users
                .Where(x => x.Email == CustomWebApplicationFactory<Program>.AdminEmail).Select(x => x.Id).SingleAsync()
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        return patient;
    });

    private Task<TherapyEntity> AddTherapyAsync(int patientId, int startOffset, int days, int? medicineId = null) => QueryAsync(async db =>
    {
        var therapy = new TherapyEntity
        {
            PatientId = patientId,
            DoctorId = await db.Patients.Where(x => x.Id == patientId).Select(x => x.DoctorId).SingleAsync(),
            DiagnosisCode = "I10",
            Diagnosis = "Hipertenzija",
            StartDate = Today.AddDays(startOffset),
            DurationDays = days,
            QrCode = Guid.NewGuid(),
            Items =
            {
                new TherapyItemEntity
                {
                    MedicineId = medicineId ?? await db.Medicines.OrderBy(x => x.Id).Select(x => x.Id).FirstAsync(),
                    Dosage = "1-0-0",
                    BoxesNeeded = 1
                }
            }
        };
        db.Therapies.Add(therapy);
        await db.SaveChangesAsync();
        return therapy;
    });
}
