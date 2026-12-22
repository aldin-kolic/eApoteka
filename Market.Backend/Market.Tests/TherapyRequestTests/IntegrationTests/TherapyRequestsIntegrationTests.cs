using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.Register;
using Market.Application.Modules.Medicines.Queries.Lookup;
using Market.Application.Modules.TherapyRequests.Queries.GetById;
using Market.Application.Modules.TherapyRequests.Queries.List;
using Market.Application.Modules.TherapyRequests.Queries.ListMy;
using Market.Domain.Entities.Therapies;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.TherapyRequestTests.IntegrationTests;

/// <summary>
/// Zahtjevi za terapiju (/TherapyRequests): pacijent salje i vidi samo svoje, doktor obradjuje samo one poslane njemu.
/// Pacijent i doktor se uzimaju iz kartona prijavljenog korisnika, nikad iz tijela zahtjeva.
/// Testovi dijele istu InMemory bazu, zato svaki test uzima lijek za koji jos nema nijednog zahtjeva.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class TherapyRequestsIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Patient1Email = "patient1@eapoteka.local";
    private const string Patient2Email = "patient2@eapoteka.local";
    private const string Patient3Email = "patient3@eapoteka.local";
    private const string PatientPassword = "Patient123!";
    private const string DoctorEmail = "doctor1@eapoteka.local";
    private const string Doctor2Email = "doctor2@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";

    private Task<HttpClient> PatientClientAsync(string email = Patient1Email) =>
        factory.GetAuthenticatedClientAsync(email, PatientPassword);

    private Task<HttpClient> PharmacistClientAsync() => factory.GetAuthenticatedClientAsync(
        CustomWebApplicationFactory<Program>.PharmacistEmail,
        CustomWebApplicationFactory<Program>.PharmacistPassword);

    /// <summary>Upravo registrovan korisnik: ima ulogu pacijenta, ali ga doktor jos nije unio (nema karton).</summary>
    private async Task<HttpClient> ClientWithoutPatientRecordAsync()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            Firstname = "Bez",
            Lastname = "Kartona",
            Email = $"bez-kartona-{Guid.NewGuid():N}@eapoteka.local",
            Password = PatientPassword
        });
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<RegisterCommandDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        return client;
    }

    private async Task<int> UnusedMedicineIdAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await db.Medicines
            .Where(m => !db.TherapyRequests.Any(r => r.MedicineId == m.Id))
            .OrderBy(m => m.Id)
            .Select(m => m.Id)
            .FirstAsync();
    }

    private async Task<TherapyRequestEntity> GetFromDatabaseAsync(int id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await db.TherapyRequests.AsNoTracking().Include(x => x.Patient).SingleAsync(x => x.Id == id);
    }

    /// <summary>Priprema stanja za test: status mijenjamo direktno u bazi, bez poziva API-ja.</summary>
    private async Task SetStatusAsync(int id, TherapyRequestStatus status, string? doctorComment = null)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var request = await db.TherapyRequests.SingleAsync(x => x.Id == id);
        request.Status = status;
        request.DoctorComment = doctorComment;
        await db.SaveChangesAsync();
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, int medicineId, string note = "Molim Vas za novi recept.") =>
        client.PostAsJsonAsync("/TherapyRequests", new { MedicineId = medicineId, Note = note });

    private static async Task<int> CreateAsync(HttpClient client, int medicineId, string note = "Molim Vas za novi recept.")
    {
        var response = await PostAsync(client, medicineId, note);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
    }

    private static async Task<PageResult<ListMyTherapyRequestsQueryDto>> ListAsync(HttpClient client, string query = "Paging.PageSize=100") =>
        (await client.GetFromJsonAsync<PageResult<ListMyTherapyRequestsQueryDto>>($"/TherapyRequests/my?{query}"))!;

    private Task<HttpClient> DoctorClientAsync(string email = DoctorEmail) =>
        factory.GetAuthenticatedClientAsync(email, DoctorPassword);

    private static async Task<PageResult<ListTherapyRequestsQueryDto>> DoctorListAsync(HttpClient client, string query = "Paging.PageSize=100") =>
        (await client.GetFromJsonAsync<PageResult<ListTherapyRequestsQueryDto>>($"/TherapyRequests?{query}"))!;

    private static Task<HttpResponseMessage> ApproveAsync(HttpClient client, int id) =>
        client.PutAsync($"/TherapyRequests/{id}/approve", null);

    private static Task<HttpResponseMessage> RejectAsync(HttpClient client, int id, string? reason) =>
        client.PutAsJsonAsync($"/TherapyRequests/{id}/reject", new { Reason = reason });

    /// <summary>Svi endpointi za doktora: lista, detalji, prihvati, odbij.</summary>
    private static async Task<HttpResponseMessage[]> CallDoctorEndpointsAsync(HttpClient client, int id) =>
    [
        await client.GetAsync("/TherapyRequests"),
        await client.GetAsync($"/TherapyRequests/{id}"),
        await ApproveAsync(client, id),
        await RejectAsync(client, id, "Razlog")
    ];

    private sealed class CreatedIdDto
    {
        public int Id { get; set; }
    }

    // ---------------------------------------------------------------- Pristup

    [Fact]
    public async Task ListAndCreate_WithoutToken_Return401()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/TherapyRequests/my")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PostAsync(client, 1)).StatusCode);
    }

    [Theory]
    [InlineData(DoctorEmail, DoctorPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task ListAndCreate_NotPatient_Return403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/TherapyRequests/my")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await PostAsync(client, 1)).StatusCode);
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_ReturnsOnlyOwnRequests()
    {
        var patient1 = await PatientClientAsync();
        var patient2 = await PatientClientAsync(Patient2Email);
        var id = await CreateAsync(patient1, await UnusedMedicineIdAsync());

        Assert.Contains((await ListAsync(patient1)).Items, x => x.Id == id);
        Assert.DoesNotContain((await ListAsync(patient2)).Items, x => x.Id == id);
        // Nepoznat parametar se ignorise: tudji zahtjevi se ne mogu dobiti preko adrese
        Assert.DoesNotContain((await ListAsync(patient2, "patientId=1&Paging.PageSize=100")).Items, x => x.Id == id);
    }

    [Fact]
    public async Task List_NewestFirst_WithPaging()
    {
        var patient = await PatientClientAsync();
        var olderId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        var newerId = await CreateAsync(patient, await UnusedMedicineIdAsync());

        var firstPage = await ListAsync(patient, "Paging.Page=1&Paging.PageSize=1");
        var secondPage = await ListAsync(patient, "Paging.Page=2&Paging.PageSize=1");

        Assert.Equal(newerId, Assert.Single(firstPage.Items).Id);
        Assert.Equal(olderId, Assert.Single(secondPage.Items).Id);
        Assert.True(firstPage.TotalItems >= 2);
    }

    [Fact]
    public async Task List_StatusFilter_ReturnsRejectedWithReason()
    {
        var patient = await PatientClientAsync();
        var pendingId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        var rejectedId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        await SetStatusAsync(rejectedId, TherapyRequestStatus.Rejected, "Potreban je pregled.");

        var page = await ListAsync(patient, "status=Rejected&Paging.PageSize=100");

        Assert.All(page.Items, x => Assert.Equal(TherapyRequestStatus.Rejected, x.Status));
        Assert.DoesNotContain(page.Items, x => x.Id == pendingId);
        Assert.Equal("Potreban je pregled.", page.Items.Single(x => x.Id == rejectedId).DoctorComment);
    }

    [Fact]
    public async Task List_StatusIsSentAsText()
    {
        var patient = await PatientClientAsync();
        await CreateAsync(patient, await UnusedMedicineIdAsync());

        var json = await patient.GetStringAsync("/TherapyRequests/my?status=Pending");

        Assert.Contains("\"status\":\"Pending\"", json);
    }

    [Fact]
    public async Task List_AccountWithoutPatientRecord_ReturnsEmptyPage()
    {
        var client = await ClientWithoutPatientRecordAsync();

        var page = await ListAsync(client);

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalItems);
    }

    // ---------------------------------------------------------------- Novi zahtjev

    [Fact]
    public async Task Create_IgnoresPatientDoctorAndStatusFromBody()
    {
        // Merima (patient3) je kod doktora 2
        var patient = await PatientClientAsync(Patient3Email);
        var medicineId = await UnusedMedicineIdAsync();

        var response = await patient.PostAsJsonAsync("/TherapyRequests", new
        {
            MedicineId = medicineId,
            Note = "  Potrosila sam lijek.  ",
            PatientId = 1,
            DoctorId = 1,
            Status = "Approved"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
        var saved = await GetFromDatabaseAsync(id);
        Assert.Equal("Merima", saved.Patient.FirstName);
        Assert.Equal(saved.Patient.DoctorId, saved.DoctorId);
        Assert.NotEqual(1, saved.DoctorId);
        Assert.Equal(medicineId, saved.MedicineId);
        Assert.Equal(TherapyRequestStatus.Pending, saved.Status);
        Assert.Equal("Potrosila sam lijek.", saved.Note);
        Assert.Null(saved.DoctorComment);
    }

    [Fact]
    public async Task Create_PendingRequestForSameMedicine_Returns409()
    {
        var patient = await PatientClientAsync();
        var medicineId = await UnusedMedicineIdAsync();
        await CreateAsync(patient, medicineId);

        var response = await PostAsync(patient, medicineId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_SameMedicineAnotherPatient_Returns201()
    {
        var medicineId = await UnusedMedicineIdAsync();
        await CreateAsync(await PatientClientAsync(), medicineId);

        var response = await PostAsync(await PatientClientAsync(Patient2Email), medicineId);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(TherapyRequestStatus.Rejected)]
    [InlineData(TherapyRequestStatus.Approved)]
    public async Task Create_AfterProcessedRequest_Returns201AndKeepsOldOne(TherapyRequestStatus oldStatus)
    {
        var patient = await PatientClientAsync();
        var medicineId = await UnusedMedicineIdAsync();
        var oldId = await CreateAsync(patient, medicineId);
        await SetStatusAsync(oldId, oldStatus);

        var newId = await CreateAsync(patient, medicineId);

        Assert.NotEqual(oldId, newId);
        Assert.Equal(oldStatus, (await GetFromDatabaseAsync(oldId)).Status);
    }

    [Fact]
    public async Task Create_AccountWithoutPatientRecord_Returns409()
    {
        var client = await ClientWithoutPatientRecordAsync();

        var response = await PostAsync(client, await UnusedMedicineIdAsync());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije povezan s kartonom", error!.Message);
    }

    [Fact]
    public async Task Create_UnknownMedicine_Returns404()
    {
        var response = await PostAsync(await PatientClientAsync(), 999_999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 10, "medicineId")]
    [InlineData(1, 0, "note")]
    [InlineData(1, TherapyRequestEntity.Constraints.NoteMaxLength + 1, "note")]
    public async Task Create_InvalidRequest_Returns400(int medicineId, int noteLength, string expectedField)
    {
        var response = await PostAsync(await PatientClientAsync(), medicineId, new string('a', noteLength));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, x => x.Field == expectedField);
    }

    // ---------------------------------------------------------------- Obrada (doktor): pristup

    [Fact]
    public async Task DoctorEndpoints_WithoutToken_Return401()
    {
        foreach (var response in await CallDoctorEndpointsAsync(factory.CreateClient(), 1))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(Patient1Email, PatientPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task DoctorEndpoints_NotDoctor_Return403(string email, string password)
    {
        var id = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync());
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        foreach (var response in await CallDoctorEndpointsAsync(client, id))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        Assert.Equal(TherapyRequestStatus.Pending, (await GetFromDatabaseAsync(id)).Status);
    }

    [Fact]
    public async Task DoctorEndpoints_AnotherDoctorsRequest_Return404AndChangeNothing()
    {
        // Selma (patient1) je kod doktora 1
        var id = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync());
        var doctor2 = await DoctorClientAsync(Doctor2Email);

        Assert.DoesNotContain((await DoctorListAsync(doctor2)).Items, x => x.Id == id);
        Assert.Equal(HttpStatusCode.NotFound, (await doctor2.GetAsync($"/TherapyRequests/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ApproveAsync(doctor2, id)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await RejectAsync(doctor2, id, "Razlog")).StatusCode);

        var saved = await GetFromDatabaseAsync(id);
        Assert.Equal(TherapyRequestStatus.Pending, saved.Status);
        Assert.Null(saved.DoctorComment);
    }

    [Fact]
    public async Task DoctorEndpoints_UnknownRequest_Return404()
    {
        var doctor = await DoctorClientAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await doctor.GetAsync("/TherapyRequests/999999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ApproveAsync(doctor, 999_999)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await RejectAsync(doctor, 999_999, "Razlog")).StatusCode);
    }

    // ---------------------------------------------------------------- Obrada (doktor): lista i detalji

    [Fact]
    public async Task DoctorList_ReturnsRequestsOfAllOwnPatients_NewestFirst()
    {
        var olderId = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync());
        var newerId = await CreateAsync(await PatientClientAsync(Patient2Email), await UnusedMedicineIdAsync());

        var page = await DoctorListAsync(await DoctorClientAsync(), "Paging.Page=1&Paging.PageSize=2");

        Assert.Equal(new[] { newerId, olderId }, page.Items.Select(x => x.Id));
        Assert.StartsWith("Haris", page.Items[0].PatientName);
        Assert.StartsWith("Selma", page.Items[1].PatientName);
    }

    [Fact]
    public async Task DoctorList_StatusFilter_ReturnsOnlyThatStatus()
    {
        var patient = await PatientClientAsync();
        var pendingId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        var approvedId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        await SetStatusAsync(approvedId, TherapyRequestStatus.Approved);

        var page = await DoctorListAsync(await DoctorClientAsync(), "status=Pending&Paging.PageSize=100");

        Assert.All(page.Items, x => Assert.Equal(TherapyRequestStatus.Pending, x.Status));
        Assert.Contains(page.Items, x => x.Id == pendingId);
        Assert.DoesNotContain(page.Items, x => x.Id == approvedId);
    }

    [Fact]
    public async Task DoctorGetById_ReturnsRequestWithPatientData()
    {
        var id = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync(), "Treba mi nova kutija.");
        var saved = await GetFromDatabaseAsync(id);

        var dto = await (await DoctorClientAsync()).GetFromJsonAsync<GetTherapyRequestByIdQueryDto>($"/TherapyRequests/{id}");

        Assert.Equal(id, dto!.Id);
        Assert.Equal(saved.PatientId, dto.PatientId);
        Assert.Equal(saved.Patient.DateOfBirth, dto.PatientDateOfBirth);
        Assert.Equal("Treba mi nova kutija.", dto.Note);
        Assert.Equal(TherapyRequestStatus.Pending, dto.Status);
        Assert.Null(dto.DoctorComment);
    }

    // ---------------------------------------------------------------- Obrada (doktor): prihvati / odbij

    [Fact]
    public async Task Approve_PendingRequest_Returns204AndPatientSeesNewStatus()
    {
        var patient = await PatientClientAsync();
        var id = await CreateAsync(patient, await UnusedMedicineIdAsync());

        var response = await ApproveAsync(await DoctorClientAsync(), id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var seenByPatient = (await ListAsync(patient)).Items.Single(x => x.Id == id);
        Assert.Equal(TherapyRequestStatus.Approved, seenByPatient.Status);
        Assert.Null(seenByPatient.DoctorComment);
    }

    [Fact]
    public async Task Reject_PendingRequest_Returns204AndPatientSeesReasonAndCanSendNewOne()
    {
        var patient = await PatientClientAsync();
        var medicineId = await UnusedMedicineIdAsync();
        var id = await CreateAsync(patient, medicineId);

        var response = await RejectAsync(await DoctorClientAsync(), id, "  Potreban je novi nalaz.  ");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var seenByPatient = (await ListAsync(patient)).Items.Single(x => x.Id == id);
        Assert.Equal(TherapyRequestStatus.Rejected, seenByPatient.Status);
        Assert.Equal("Potreban je novi nalaz.", seenByPatient.DoctorComment);

        Assert.Equal(HttpStatusCode.Created, (await PostAsync(patient, medicineId)).StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("predugacak")]
    public async Task Reject_InvalidReason_Returns400AndRequestStaysPending(string? reason)
    {
        if (reason == "predugacak")
            reason = new string('a', TherapyRequestEntity.Constraints.DoctorCommentMaxLength + 1);
        var id = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync());

        var response = await RejectAsync(await DoctorClientAsync(), id, reason);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TherapyRequestStatus.Pending, (await GetFromDatabaseAsync(id)).Status);
    }

    [Theory]
    [InlineData(TherapyRequestStatus.Approved)]
    [InlineData(TherapyRequestStatus.Rejected)]
    public async Task ApproveAndReject_AlreadyProcessed_Return409AndKeepDecision(TherapyRequestStatus status)
    {
        var id = await CreateAsync(await PatientClientAsync(), await UnusedMedicineIdAsync());
        await SetStatusAsync(id, status, "Prvi odgovor.");
        var doctor = await DoctorClientAsync();

        Assert.Equal(HttpStatusCode.Conflict, (await ApproveAsync(doctor, id)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await RejectAsync(doctor, id, "Drugi odgovor.")).StatusCode);

        var saved = await GetFromDatabaseAsync(id);
        Assert.Equal(status, saved.Status);
        Assert.Equal("Prvi odgovor.", saved.DoctorComment);
    }

    [Fact]
    public async Task Reject_UsesIdFromRoute_NotFromBody()
    {
        var patient = await PatientClientAsync();
        var routeId = await CreateAsync(patient, await UnusedMedicineIdAsync());
        var bodyId = await CreateAsync(patient, await UnusedMedicineIdAsync());

        var response = await (await DoctorClientAsync())
            .PutAsJsonAsync($"/TherapyRequests/{routeId}/reject", new { Id = bodyId, Reason = "Razlog" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(TherapyRequestStatus.Rejected, (await GetFromDatabaseAsync(routeId)).Status);
        Assert.Equal(TherapyRequestStatus.Pending, (await GetFromDatabaseAsync(bodyId)).Status);
    }

    // ---------------------------------------------------------------- Izbor lijeka

    [Fact]
    public async Task MedicinesLookup_AnyLoggedInUser_FindsByName()
    {
        foreach (var client in new[] { await PatientClientAsync(), await PharmacistClientAsync() })
        {
            var page = await client.GetFromJsonAsync<PageResult<LookupMedicinesQueryDto>>("/Medicines/lookup?search=CONCOR");

            Assert.Equal("Concor 5 mg", Assert.Single(page!.Items).Name);
        }
    }

    [Fact]
    public async Task MedicinesLookup_DoesNotExposePrice_AndRestStaysAdminOnly()
    {
        var patient = await PatientClientAsync();

        var json = await patient.GetStringAsync("/Medicines/lookup");

        Assert.DoesNotContain("price", json, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.Forbidden, (await patient.GetAsync("/Medicines")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await patient.GetAsync("/Medicines/1")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/Medicines/lookup")).StatusCode);
    }
}
