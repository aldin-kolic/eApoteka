using Market.Application.Common;
using Market.Application.Modules.Therapies.Queries.List;
using Market.Application.Modules.TherapyRequests.Queries.GetById;
using Market.Domain.Entities.Therapies;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.TherapyTests.IntegrationTests;

/// <summary>
/// Propisivanje terapije (POST /Therapies) i lista (GET /Patients/{id}/Therapies): samo doktor, samo svoj pacijent.
/// Selma, Haris, Kemal i Adnan su pacijenti doktora 1, a Merima i Jasmina doktora 2.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class TherapiesIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string DoctorEmail = "doctor1@eapoteka.local";
    private const string Doctor2Email = "doctor2@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private Task<HttpClient> DoctorClientAsync(string email = DoctorEmail) =>
        factory.GetAuthenticatedClientAsync(email, DoctorPassword);

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private Task<int> PatientIdAsync(string firstName) =>
        QueryAsync(db => db.Patients.Where(x => x.FirstName == firstName).Select(x => x.Id).SingleAsync());

    private Task<List<int>> MedicineIdsAsync(int count) =>
        QueryAsync(db => db.Medicines.OrderBy(x => x.Id).Select(x => x.Id).Take(count).ToListAsync());

    /// <summary>Zahtjev upisujemo direktno u bazu, u stanju koje test treba.</summary>
    private async Task<int> AddRequestAsync(string patientFirstName, TherapyRequestStatus status)
    {
        // Glucophage već ima zahtjev iz seeda, pa ne trošimo "slobodne" lijekove drugih testova
        return await QueryAsync(async db =>
        {
            var patient = await db.Patients.SingleAsync(x => x.FirstName == patientFirstName);
            var request = new TherapyRequestEntity
            {
                PatientId = patient.Id,
                DoctorId = patient.DoctorId,
                MedicineId = await db.Medicines.Where(x => x.Name == "Glucophage 500 mg").Select(x => x.Id).SingleAsync(),
                Note = "Test",
                Status = status
            };
            db.TherapyRequests.Add(request);
            await db.SaveChangesAsync();
            return request.Id;
        });
    }

    private Task<int> CountTherapiesAsync(int patientId) =>
        QueryAsync(db => db.Therapies.CountAsync(x => x.PatientId == patientId));

    private async Task<TherapyRequest> ValidRequestAsync(string patientFirstName = "Kemal")
    {
        var medicines = await MedicineIdsAsync(2);
        return new TherapyRequest
        {
            PatientId = await PatientIdAsync(patientFirstName),
            StartDate = Today,
            Items = [new() { MedicineId = medicines[0] }, new() { MedicineId = medicines[1], Dosage = "0-0-1" }]
        };
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, object request) =>
        client.PostAsJsonAsync("/Therapies", request);

    private Task<int> MedicineIdAsync(string name) =>
        QueryAsync(db => db.Medicines.Where(x => x.Name == name).Select(x => x.Id).SingleAsync());

    // ---------------------------------------------------------------- Broj kutija

    [Fact]
    public async Task Create_InsulinAndTablets_SavesBoxesNeeded()
    {
        var doctor = await DoctorClientAsync();
        var request = await ValidRequestAsync();
        request.DurationDays = 30;
        request.Items =
        [
            new() { MedicineId = await MedicineIdAsync("Lantus 100 j./ml"), Dosage = "10-0-10" }, // 600 j. = 2 pena -> 1 kutija
            new() { MedicineId = await MedicineIdAsync("Concor 5 mg"), Dosage = "1-0-1" }         // 60 tableta -> 2 kutije
        ];

        var response = await PostAsync(doctor, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var page = await doctor.GetFromJsonAsync<PageResult<ListTherapiesQueryDto>>($"/Patients/{request.PatientId}/Therapies");
        var items = page!.Items.OrderByDescending(x => x.Id).First().Items;

        Assert.Equal((1, 5, true), (items[0].BoxesNeeded, items[0].PackageSize, items[0].IsDosedInUnits));
        Assert.Equal((2, 30, false), (items[1].BoxesNeeded, items[1].PackageSize, items[1].IsDosedInUnits));
    }

    [Fact]
    public async Task Create_TwoDigitDosageForTablets_Return400OnThatItem()
    {
        var doctor = await DoctorClientAsync();
        var request = await ValidRequestAsync();
        request.Items[1].Dosage = "12-0-0";

        var response = await PostAsync(doctor, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("items[1].dosage", await response.Content.ReadAsStringAsync());
    }

    // ---------------------------------------------------------------- Pristup

    [Fact]
    public async Task ListAndCreate_WithoutToken_Return401()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/Patients/1/Therapies")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PostAsync(client, await ValidRequestAsync())).StatusCode);
    }

    [Theory]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task ListAndCreate_NotDoctor_Return403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/Patients/1/Therapies")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await PostAsync(client, await ValidRequestAsync())).StatusCode);
    }

    [Theory]
    [InlineData(true)]   // pacijent drugog doktora
    [InlineData(false)]  // pacijent ne postoji
    public async Task ListAndCreate_NotOwnPatient_Return404(bool exists)
    {
        var doctor = await DoctorClientAsync();
        var request = await ValidRequestAsync("Jasmina");
        if (!exists)
            request.PatientId = 999_999;

        Assert.Equal(HttpStatusCode.NotFound, (await doctor.GetAsync($"/Patients/{request.PatientId}/Therapies")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(doctor, request)).StatusCode);
        Assert.Equal(0, await CountTherapiesAsync(request.PatientId));
    }

    // ---------------------------------------------------------------- Propisivanje

    [Fact]
    public async Task Create_SavesTherapyWithItems_AndDoctorFromToken()
    {
        var request = await ValidRequestAsync();
        var findingId = await QueryAsync(db => db.SpecialistFindings
            .Where(x => x.PatientId == request.PatientId).Select(x => x.Id).FirstAsync());
        var doctorId = await QueryAsync(db => db.Users.Where(x => x.Email == DoctorEmail).Select(x => x.Id).SingleAsync());
        var otherDoctorId = await QueryAsync(db => db.Users.Where(x => x.Email == Doctor2Email).Select(x => x.Id).SingleAsync());

        var response = await PostAsync(await DoctorClientAsync(), new
        {
            request.PatientId,
            DoctorId = otherDoctorId, // mora biti ignorisano
            SpecialistFindingId = findingId,
            DiagnosisCode = " e11.9 ",
            Diagnosis = "  Dijabetes  ",
            StartDate = Today.AddDays(2),
            DurationDays = 90,
            Items = new[]
            {
                new { request.Items[0].MedicineId, Dosage = "1-0-1", Instructions = (string?)"  Uz obrok " },
                new { request.Items[1].MedicineId, Dosage = "0-0-1", Instructions = (string?)null }
            }
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
        var saved = await QueryAsync(db => db.Therapies.AsNoTracking().Include(x => x.Items).SingleAsync(x => x.Id == id));

        Assert.Equal(request.PatientId, saved.PatientId);
        Assert.Equal(doctorId, saved.DoctorId);
        Assert.Equal(findingId, saved.SpecialistFindingId);
        Assert.Null(saved.TherapyRequestId);
        Assert.Equal("E11.9", saved.DiagnosisCode);
        Assert.Equal("Dijabetes", saved.Diagnosis);
        Assert.Equal(Today.AddDays(2), saved.StartDate);
        Assert.Equal(90, saved.DurationDays);

        var items = saved.Items.OrderBy(x => x.Id).ToList();
        Assert.Equal(request.Items.Select(x => x.MedicineId), items.Select(x => x.MedicineId));
        Assert.Equal(new[] { "1-0-1", "0-0-1" }, items.Select(x => x.Dosage));
        Assert.Equal(new[] { "Uz obrok", null }, items.Select(x => x.Instructions));
    }

    [Fact]
    public async Task Create_InvalidRequest_Returns400AndSavesNothing()
    {
        // Sva pravila su pokrivena unit testovima validatora; ovdje samo da se validator zaista poziva
        var request = await ValidRequestAsync();
        request.DurationDays = 91;
        request.Items[1].Dosage = "1-1";
        var before = await CountTherapiesAsync(request.PatientId);

        var response = await PostAsync(await DoctorClientAsync(), request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = (await response.Content.ReadAsStringAsync()).ToLowerInvariant();
        Assert.Contains("durationdays", body);
        Assert.Contains("items[1].dosage", body);
        Assert.Equal(before, await CountTherapiesAsync(request.PatientId));
    }

    [Fact]
    public async Task Create_FindingOfAnotherPatient_Returns404()
    {
        var request = await ValidRequestAsync();
        request.SpecialistFindingId = await QueryAsync(db => db.SpecialistFindings
            .Where(x => x.Patient.FirstName == "Haris").Select(x => x.Id).FirstAsync());

        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(await DoctorClientAsync(), request)).StatusCode);
    }

    [Fact]
    public async Task Create_OneUnknownMedicine_Returns404AndSavesNothing()
    {
        var request = await ValidRequestAsync();
        request.Items[1].MedicineId = 999_999;
        var before = await CountTherapiesAsync(request.PatientId);

        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(await DoctorClientAsync(), request)).StatusCode);
        Assert.Equal(before, await CountTherapiesAsync(request.PatientId));
    }

    // ---------------------------------------------------------------- Propisivanje iz zahtjeva

    [Fact]
    public async Task Create_FromApprovedRequest_WorksOnlyOnce()
    {
        var doctor = await DoctorClientAsync();
        var request = await ValidRequestAsync("Haris");
        request.TherapyRequestId = await AddRequestAsync("Haris", TherapyRequestStatus.Approved);

        var before = await doctor.GetFromJsonAsync<GetTherapyRequestByIdQueryDto>($"/TherapyRequests/{request.TherapyRequestId}");
        Assert.Null(before!.TherapyId);

        var response = await PostAsync(doctor, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;

        var after = await doctor.GetFromJsonAsync<GetTherapyRequestByIdQueryDto>($"/TherapyRequests/{request.TherapyRequestId}");
        Assert.Equal(id, after!.TherapyId);
        Assert.True(after.MedicineId > 0);

        Assert.Equal(HttpStatusCode.Conflict, (await PostAsync(doctor, request)).StatusCode);
    }

    [Theory]
    [InlineData(TherapyRequestStatus.Pending)]
    [InlineData(TherapyRequestStatus.Rejected)]
    public async Task Create_RequestNotApproved_Returns409(TherapyRequestStatus status)
    {
        var request = await ValidRequestAsync("Haris");
        request.TherapyRequestId = await AddRequestAsync("Haris", status);

        Assert.Equal(HttpStatusCode.Conflict, (await PostAsync(await DoctorClientAsync(), request)).StatusCode);
    }

    [Theory]
    [InlineData("Selma")]   // drugi pacijent istog doktora
    [InlineData("Merima")]  // pacijent drugog doktora
    public async Task Create_RequestOfAnotherPatient_Returns404(string requestOwner)
    {
        var request = await ValidRequestAsync("Haris");
        request.TherapyRequestId = await AddRequestAsync(requestOwner, TherapyRequestStatus.Approved);

        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(await DoctorClientAsync(), request)).StatusCode);
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_NewestFirst_WithEndDateActiveFlagAndPaging()
    {
        // Adnana koristi samo ovaj test
        var patientId = await PatientIdAsync("Adnan");
        var doctor = await DoctorClientAsync();
        var medicineId = (await MedicineIdsAsync(1))[0];
        await QueryAsync(async db =>
        {
            var doctorId = await db.Patients.Where(x => x.Id == patientId).Select(x => x.DoctorId).SingleAsync();
            // (početak u odnosu na danas, trajanje): završila juče, završava danas, počinje sutra
            foreach (var (start, days) in new[] { (-10, 10), (-9, 10), (1, 1) })
            {
                db.Therapies.Add(new TherapyEntity
                {
                    PatientId = patientId,
                    DoctorId = doctorId,
                    DiagnosisCode = "I10",
                    Diagnosis = "Hipertenzija",
                    StartDate = Today.AddDays(start),
                    DurationDays = days,
                    QrCode = Guid.NewGuid(),
                    Items = { new TherapyItemEntity { MedicineId = medicineId, Dosage = "1-0-0" } }
                });
            }
            return await db.SaveChangesAsync();
        });

        var all = await doctor.GetFromJsonAsync<PageResult<ListTherapiesQueryDto>>($"/Patients/{patientId}/Therapies");

        Assert.Equal(new[] { Today.AddDays(1), Today.AddDays(-9), Today.AddDays(-10) }, all!.Items.Select(x => x.StartDate));
        Assert.Equal(new[] { Today.AddDays(1), Today, Today.AddDays(-1) }, all.Items.Select(x => x.EndDate));
        Assert.Equal(new[] { false, true, false }, all.Items.Select(x => x.IsActive));
        var item = Assert.Single(all.Items[0].Items);
        Assert.Equal("1-0-0", item.Dosage);
        Assert.NotEmpty(item.MedicineName);

        var second = await doctor.GetFromJsonAsync<PageResult<ListTherapiesQueryDto>>(
            $"/Patients/{patientId}/Therapies?Paging.Page=2&Paging.PageSize=2");
        Assert.Equal(3, second!.TotalItems);
        Assert.Equal(Today.AddDays(-10), Assert.Single(second.Items).StartDate);
    }

    private sealed class CreatedIdDto
    {
        public int Id { get; set; }
    }

    private sealed class TherapyRequest
    {
        public int PatientId { get; set; }
        public int? TherapyRequestId { get; set; }
        public int? SpecialistFindingId { get; set; }
        public string DiagnosisCode { get; set; } = "E11.9";
        public string Diagnosis { get; set; } = "Dijabetes melitus tip 2";
        public DateOnly StartDate { get; set; }
        public int DurationDays { get; set; } = 30;
        public List<TherapyItem> Items { get; set; } = [];
    }

    private sealed class TherapyItem
    {
        public int MedicineId { get; set; }
        public string Dosage { get; set; } = "1-0-1";
        public string? Instructions { get; set; }
    }
}
