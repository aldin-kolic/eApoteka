using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.Register;
using Market.Application.Modules.Therapies.Queries.ListMy;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Therapies;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.TherapyTests.IntegrationTests;

/// <summary>Terapije prijavljenog pacijenta (GET /Therapies/my): samo pacijent i samo svoje.</summary>
[Collection(IntegrationTestCollection.Name)]
public class MyTherapiesIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Url = "/Therapies/my";
    private const string Patient1Email = "patient1@eapoteka.local";
    private const string DoctorEmail = "doctor1@eapoteka.local";
    private const string PatientPassword = "Patient123!";
    private const string DoctorPassword = "Doctor123!";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private static async Task<PageResult<ListMyTherapiesQueryDto>> GetMyAsync(HttpClient client, string queryString = "") =>
        (await client.GetFromJsonAsync<PageResult<ListMyTherapiesQueryDto>>(Url + queryString))!;

    /// <summary>Upravo registrovan korisnik: ima ulogu pacijenta, ali još nema karton.</summary>
    private async Task<(HttpClient Client, string Email)> RegisterAsync()
    {
        var client = factory.CreateClient();
        var email = $"moje-terapije-{Guid.NewGuid():N}@eapoteka.local";
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            Firstname = "Moje",
            Lastname = "Terapije",
            Email = email,
            Password = PatientPassword
        });
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<RegisterCommandDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        return (client, email);
    }

    // ---------------------------------------------------------------- Pristup

    [Fact]
    public async Task ListMy_WithoutToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync(Url)).StatusCode);
    }

    [Theory]
    [InlineData(DoctorEmail, DoctorPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task ListMy_NotPatient_Returns403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Url)).StatusCode);
    }

    // ---------------------------------------------------------------- Podaci

    [Fact]
    public async Task ListMy_AccountWithoutPatientRecord_ReturnsEmptyPage()
    {
        var (client, _) = await RegisterAsync();

        var page = await GetMyAsync(client);

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalItems);
    }

    [Fact]
    public async Task ListMy_ReturnsOnlyOwnTherapies_WithDetails()
    {
        // Tuđa terapija postoji u bazi, ali je Selma ne smije vidjeti
        var otherId = await AddTherapyAsync(await PatientIdByEmailAsync("patient2@eapoteka.local"), 0, 10);
        var client = await factory.GetAuthenticatedClientAsync(Patient1Email, PatientPassword);

        var page = await GetMyAsync(client, "?Paging.PageSize=100");

        var expectedIds = await QueryAsync(db => db.Therapies
            .Where(x => x.Patient.User!.Email == Patient1Email).Select(x => x.Id).OrderBy(x => x).ToListAsync());
        Assert.NotEmpty(expectedIds);
        Assert.Equal(expectedIds, page.Items.Select(x => x.Id).Order());
        Assert.DoesNotContain(otherId, page.Items.Select(x => x.Id));

        var seeded = page.Items.Single(x => x.Items.Any(i => i.MedicineName == "Glucophage 500 mg" && i.Instructions == "Uz obrok"));
        var doctorName = await QueryAsync(db => db.Users
            .Where(x => x.Email == DoctorEmail).Select(x => x.Firstname + " " + x.Lastname).SingleAsync());
        var savedCode = await QueryAsync(db => db.Therapies.Where(x => x.Id == seeded.Id).Select(x => x.QrCode).SingleAsync());

        Assert.Equal(doctorName, seeded.DoctorName);
        Assert.Equal(savedCode, seeded.QrCode);
        var item = Assert.Single(seeded.Items);
        Assert.Equal("1-0-1", item.Dosage);
        Assert.True(item.BoxesNeeded > 0);
        Assert.Equal(item.BoxesNeeded, item.BoxesRemaining);
    }

    [Fact]
    public async Task ListMy_NewestFirst_WithStatusAndPaging()
    {
        var (client, email) = await RegisterAsync();
        var patientId = await AddPatientRecordAsync(email);
        // Završila juče, završava danas, počinje sutra
        await AddTherapyAsync(patientId, -10, 10);
        await AddTherapyAsync(patientId, -9, 10);
        await AddTherapyAsync(patientId, 1, 1);

        var all = await GetMyAsync(client);

        Assert.Equal(new[] { Today.AddDays(1), Today.AddDays(-9), Today.AddDays(-10) }, all.Items.Select(x => x.StartDate));
        Assert.Equal(new[] { Today.AddDays(1), Today, Today.AddDays(-1) }, all.Items.Select(x => x.EndDate));
        Assert.Equal(new[] { false, true, false }, all.Items.Select(x => x.IsActive));

        var second = await GetMyAsync(client, "?Paging.Page=2&Paging.PageSize=2");
        Assert.Equal(3, second.TotalItems);
        Assert.Equal(Today.AddDays(-10), Assert.Single(second.Items).StartDate);
    }

    // ---------------------------------------------------------------- QR kod

    [Fact]
    public async Task Create_EveryTherapyGetsItsOwnQrCode()
    {
        var doctor = await factory.GetAuthenticatedClientAsync(DoctorEmail, DoctorPassword);
        var patientId = await QueryAsync(db => db.Patients.Where(x => x.FirstName == "Kemal").Select(x => x.Id).SingleAsync());
        var medicineId = await QueryAsync(db => db.Medicines.OrderBy(x => x.Id).Select(x => x.Id).FirstAsync());
        var ignoredCode = Guid.NewGuid();
        var ids = new List<int>();

        for (var i = 0; i < 2; i++)
        {
            var response = await doctor.PostAsJsonAsync("/Therapies", new
            {
                PatientId = patientId,
                DiagnosisCode = "I10",
                Diagnosis = "Hipertenzija",
                StartDate = Today,
                DurationDays = 30,
                QrCode = ignoredCode, // kod određuje server
                Items = new[] { new { MedicineId = medicineId, Dosage = "1-0-0" } }
            });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            ids.Add((await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id);
        }

        var codes = await QueryAsync(db => db.Therapies.Where(x => ids.Contains(x.Id)).Select(x => x.QrCode).ToListAsync());

        Assert.Equal(2, codes.Distinct().Count());
        Assert.DoesNotContain(Guid.Empty, codes);
        Assert.DoesNotContain(ignoredCode, codes);
    }

    // ---------------------------------------------------------------- Priprema podataka

    private Task<int> PatientIdByEmailAsync(string email) =>
        QueryAsync(db => db.Patients.Where(x => x.User!.Email == email).Select(x => x.Id).SingleAsync());

    private Task<int> AddTherapyAsync(int patientId, int startOffset, int days) => QueryAsync(async db =>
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
                    MedicineId = await db.Medicines.OrderBy(x => x.Id).Select(x => x.Id).FirstAsync(),
                    Dosage = "1-0-0",
                    BoxesNeeded = 1
                }
            }
        };
        db.Therapies.Add(therapy);
        await db.SaveChangesAsync();
        return therapy.Id;
    });

    private Task<int> AddPatientRecordAsync(string email) => QueryAsync(async db =>
    {
        var patient = new PatientEntity
        {
            Jmbg = "0101990000001",
            FirstName = "Moje",
            LastName = "Terapije",
            DateOfBirth = new DateOnly(1990, 1, 1),
            // Namjerno ne doktor iz seeda, da se ne promijene liste pacijenata u drugim testovima
            DoctorId = await db.Users
                .Where(x => x.Email == CustomWebApplicationFactory<Program>.AdminEmail).Select(x => x.Id).SingleAsync(),
            UserId = await db.Users.Where(x => x.Email == email).Select(x => x.Id).SingleAsync()
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        return patient.Id;
    });

    private sealed class CreatedIdDto
    {
        public int Id { get; set; }
    }
}
