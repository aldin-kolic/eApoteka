using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Therapies;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.NotificationTests.IntegrationTests;

/// <summary>
/// Obavijest nastaje uz doktorovu akciju (prihvati, odbij, propiši terapiju) i pripada nalogu pacijenta.
/// Haris (patient2) ima nalog, a Kemal nema. Oba su pacijenti doktora 1.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class NotificationCreationIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string PatientEmail = "patient2@eapoteka.local";
    private const string DoctorEmail = "doctor1@eapoteka.local";
    private const string Doctor2Email = "doctor2@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";
    private const string MedicineName = "Glucophage 500 mg";

    private Task<HttpClient> DoctorClientAsync(string email = DoctorEmail) =>
        factory.GetAuthenticatedClientAsync(email, DoctorPassword);

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private Task<int> LastNotificationIdAsync() =>
        QueryAsync(async db => await db.Notifications.MaxAsync(x => (int?)x.Id) ?? 0);

    /// <summary>Sve obavijesti nastale poslije zadane, bez obzira kome pripadaju.</summary>
    private Task<List<NotificationEntity>> NewNotificationsAsync(int afterId) =>
        QueryAsync(db => db.Notifications.AsNoTracking().Include(x => x.User).Where(x => x.Id > afterId).ToListAsync());

    private Task<int> PatientIdAsync(bool withAccount) => QueryAsync(db => db.Patients
        .Where(x => withAccount ? x.User!.Email == PatientEmail : x.FirstName == "Kemal" && x.UserId == null)
        .Select(x => x.Id)
        .SingleAsync());

    /// <summary>Zahtjev upisujemo direktno u bazu, u stanju koje test treba.</summary>
    private async Task<int> AddRequestAsync(TherapyRequestStatus status, bool withAccount = true)
    {
        var patientId = await PatientIdAsync(withAccount);
        return await QueryAsync(async db =>
        {
            var request = new TherapyRequestEntity
            {
                PatientId = patientId,
                DoctorId = await db.Patients.Where(x => x.Id == patientId).Select(x => x.DoctorId).SingleAsync(),
                MedicineId = await db.Medicines.Where(x => x.Name == MedicineName).Select(x => x.Id).SingleAsync(),
                Note = "Test",
                Status = status
            };
            db.TherapyRequests.Add(request);
            await db.SaveChangesAsync();
            return request.Id;
        });
    }

    private static Task<HttpResponseMessage> ProcessAsync(HttpClient doctor, int id, bool approve) => approve
        ? doctor.PutAsync($"/TherapyRequests/{id}/approve", null)
        : doctor.PutAsJsonAsync($"/TherapyRequests/{id}/reject", new { Reason = "Potreban je novi nalaz." });

    private async Task<HttpResponseMessage> PrescribeAsync(
        HttpClient doctor, bool withAccount = true, int? medicineId = null, int? therapyRequestId = null)
    {
        medicineId ??= await QueryAsync(db => db.Medicines.Where(x => x.Name == MedicineName).Select(x => x.Id).SingleAsync());
        return await doctor.PostAsJsonAsync("/Therapies", new
        {
            PatientId = await PatientIdAsync(withAccount),
            TherapyRequestId = therapyRequestId,
            DiagnosisCode = "I10",
            Diagnosis = "  Hipertenzija  ",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            DurationDays = 30,
            Items = new[] { new { MedicineId = medicineId, Dosage = "1-0-0" } }
        });
    }

    // ---------------------------------------------------------------- Uspješna akcija

    [Theory]
    [InlineData(true, NotificationType.TherapyRequestApproved)]
    [InlineData(false, NotificationType.TherapyRequestRejected)]
    public async Task ProcessRequest_CreatesOneUnreadNotificationForPatient(bool approve, NotificationType expectedType)
    {
        var requestId = await AddRequestAsync(TherapyRequestStatus.Pending);
        var lastId = await LastNotificationIdAsync();

        var response = await ProcessAsync(await DoctorClientAsync(), requestId, approve);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var notification = Assert.Single(await NewNotificationsAsync(lastId));
        Assert.Equal(PatientEmail, notification.User.Email);
        Assert.Equal(expectedType, notification.Type);
        Assert.Equal(MedicineName, notification.Subject);
        Assert.False(notification.IsRead);
    }

    [Fact]
    public async Task CreateTherapy_CreatesOneUnreadNotificationForPatient()
    {
        var lastId = await LastNotificationIdAsync();

        var response = await PrescribeAsync(await DoctorClientAsync());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var notification = Assert.Single(await NewNotificationsAsync(lastId));
        Assert.Equal(PatientEmail, notification.User.Email);
        Assert.Equal(NotificationType.TherapyPrescribed, notification.Type);
        Assert.Equal("Hipertenzija", notification.Subject);
        Assert.False(notification.IsRead);
    }

    // ---------------------------------------------------------------- Pacijent bez naloga

    [Theory]
    [InlineData(true, TherapyRequestStatus.Approved)]
    [InlineData(false, TherapyRequestStatus.Rejected)]
    public async Task ProcessRequest_PatientWithoutAccount_SucceedsWithoutNotification(bool approve, TherapyRequestStatus expectedStatus)
    {
        var requestId = await AddRequestAsync(TherapyRequestStatus.Pending, withAccount: false);
        var lastId = await LastNotificationIdAsync();

        var response = await ProcessAsync(await DoctorClientAsync(), requestId, approve);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(expectedStatus, await QueryAsync(db => db.TherapyRequests
            .Where(x => x.Id == requestId).Select(x => x.Status).SingleAsync()));
        Assert.Empty(await NewNotificationsAsync(lastId));
    }

    [Fact]
    public async Task CreateTherapy_PatientWithoutAccount_SucceedsWithoutNotification()
    {
        var lastId = await LastNotificationIdAsync();

        var response = await PrescribeAsync(await DoctorClientAsync(), withAccount: false);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Empty(await NewNotificationsAsync(lastId));
    }

    // ---------------------------------------------------------------- Neuspjela akcija

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ProcessRequest_NotFoundOrAlreadyProcessed_CreatesNoNotification(bool approve)
    {
        var pendingId = await AddRequestAsync(TherapyRequestStatus.Pending);
        var processedId = await AddRequestAsync(TherapyRequestStatus.Approved);
        var lastId = await LastNotificationIdAsync();

        var otherDoctor = await ProcessAsync(await DoctorClientAsync(Doctor2Email), pendingId, approve);
        var processed = await ProcessAsync(await DoctorClientAsync(), processedId, approve);

        Assert.Equal(HttpStatusCode.NotFound, otherDoctor.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, processed.StatusCode);
        Assert.Empty(await NewNotificationsAsync(lastId));
    }

    [Fact]
    public async Task CreateTherapy_NotFoundOrConflict_CreatesNoNotification()
    {
        var pendingId = await AddRequestAsync(TherapyRequestStatus.Pending);
        var lastId = await LastNotificationIdAsync();
        var doctor = await DoctorClientAsync();

        var unknownMedicine = await PrescribeAsync(doctor, medicineId: 999_999);
        var pendingRequest = await PrescribeAsync(doctor, therapyRequestId: pendingId);

        Assert.Equal(HttpStatusCode.NotFound, unknownMedicine.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, pendingRequest.StatusCode);
        Assert.Empty(await NewNotificationsAsync(lastId));
    }
}
