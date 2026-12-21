using Market.Application.Common;
using Market.Application.Modules.Patients.Queries.List;
using Market.Application.Modules.SpecialistFindings.Queries.List;
using Market.Domain.Entities.Patients;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SpecialistFindingTests.IntegrationTests;

/// <summary>
/// Nalazi specijalista (/Patients/{patientId}/Findings): doktor vidi i dodaje nalaze samo
/// svojim pacijentima (tudji i nepostojeci -> 404), lista je od najnovijeg nalaza.
/// Testovi dijele istu InMemory bazu, zato svaki test koji dodaje nalaze napravi svog
/// novog pacijenta (rodjen 01.01.1985) i ne ocekuje nista o nalazima iz seeda.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class SpecialistFindingsIntegrationTests
{
    private const string Doctor1Email = "doctor1@eapoteka.local";
    private const string Doctor2Email = "doctor2@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";

    private static readonly DateOnly PatientDateOfBirth = new(1985, 1, 1);

    // Brojac za NewJmbg (region 16 - ne koriste ga ni seed ni PatientsIntegrationTests)
    private static int _jmbgCounter;

    private readonly CustomWebApplicationFactory<Program> _factory;

    public SpecialistFindingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> Doctor1ClientAsync() => _factory.GetAuthenticatedClientAsync(Doctor1Email, DoctorPassword);

    private Task<HttpClient> Doctor2ClientAsync() => _factory.GetAuthenticatedClientAsync(Doctor2Email, DoctorPassword);

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private static string NewJmbg()
    {
        while (true)
        {
            var serial = Interlocked.Increment(ref _jmbgCounter);
            var first12 = "0101985" + "16" + serial.ToString("D3");
            for (var control = 0; control <= 9; control++)
            {
                var jmbg = first12 + control;
                if (Jmbg.IsValid(jmbg))
                    return jmbg;
            }
        }
    }

    /// <summary>Doktor 1 doda novog pacijenta (bez nalaza) i vrati njegov Id.</summary>
    private static async Task<int> CreatePatientAsync(HttpClient doctor)
    {
        var response = await doctor.PostAsJsonAsync("/Patients", new
        {
            Jmbg = NewJmbg(),
            FirstName = "Nalaz",
            LastName = "Test",
            DateOfBirth = PatientDateOfBirth,
            City = "Mostar"
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
    }

    private static object FindingRequest(
        DateOnly findingDate,
        string diagnosisCode = "I10",
        string specialistName = "dr. Edin Mehić",
        string specialty = "Kardiologija",
        string diagnosis = "Esencijalna (primarna) hipertenzija",
        string description = "TA 150/95 mmHg. Preporuka: kontrola za 6 sedmica.") => new
    {
        FindingDate = findingDate,
        SpecialistName = specialistName,
        Specialty = specialty,
        DiagnosisCode = diagnosisCode,
        Diagnosis = diagnosis,
        Description = description
    };

    private static async Task<PageResult<ListFindingsQueryDto>> ListAsync(HttpClient client, int patientId, string query = "")
    {
        return (await client.GetFromJsonAsync<PageResult<ListFindingsQueryDto>>($"/Patients/{patientId}/Findings?{query}"))!;
    }

    private static async Task<FieldErrorDto[]> ReadFieldErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        return error!.Errors!.ToArray();
    }

    /// <summary>Id nekog pacijenta doktora 2 (iz seeda).</summary>
    private async Task<int> AnyDoctor2PatientIdAsync()
    {
        var doctor2 = await Doctor2ClientAsync();
        var page = await doctor2.GetFromJsonAsync<PageResult<ListPatientsQueryDto>>("/Patients?Paging.PageSize=1");
        return page!.Items.First().Id;
    }

    private sealed class CreatedIdDto
    {
        public int Id { get; set; }
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_OwnPatientWithoutFindings_ReturnsEmptyPage()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        // Act
        var page = await ListAsync(doctor1, patientId);

        // Assert: 200 + prazna lista (a ne 404 - pacijent postoji, samo nema nalaza)
        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalItems);
    }

    [Fact]
    public async Task List_ReturnsNewestFirst_WithPaging()
    {
        // Arrange: tri nalaza, namjerno dodana mimo redoslijeda datuma
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);
        foreach (var daysAgo in new[] { 30, 5, 100 })
        {
            var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings", FindingRequest(Today.AddDays(-daysAgo)));
            response.EnsureSuccessStatusCode();
        }

        // Act
        var all = await ListAsync(doctor1, patientId);
        var secondPage = await ListAsync(doctor1, patientId, "Paging.Page=2&Paging.PageSize=1");

        // Assert
        Assert.Equal(
            new[] { Today.AddDays(-5), Today.AddDays(-30), Today.AddDays(-100) },
            all.Items.Select(x => x.FindingDate).ToArray());
        Assert.Equal(3, secondPage.TotalItems);
        Assert.Equal(Today.AddDays(-30), Assert.Single(secondPage.Items).FindingDate);
    }

    [Fact]
    public async Task List_OtherDoctorsPatient_ReturnsNotFound()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();
        var doctor2PatientId = await AnyDoctor2PatientIdAsync();

        // Act
        var response = await doctor1.GetAsync($"/Patients/{doctor2PatientId}/Findings");

        // Assert: tudji pacijent izgleda isto kao nepostojeci
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_NonExistingPatient_ReturnsNotFound()
    {
        var doctor1 = await Doctor1ClientAsync();

        var response = await doctor1.GetAsync("/Patients/999999/Findings");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    public async Task List_NotDoctor_ReturnsForbidden(string email, string password)
    {
        var client = await _factory.GetAuthenticatedClientAsync(email, password);

        var response = await client.GetAsync("/Patients/1/Findings");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_Anonymous_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().GetAsync("/Patients/1/Findings");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------------------------------------------------------------- Novi nalaz

    [Fact]
    public async Task Create_Valid_Returns201_TrimsAndUppercasesCode_AndShowsInList()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        // Act: razmaci sa strane i sifra malim slovima
        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings",
            FindingRequest(Today, diagnosisCode: " e11.9 ", specialistName: "  dr. Mirza Halilović "));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;

        var finding = Assert.Single((await ListAsync(doctor1, patientId)).Items);
        Assert.Equal(id, finding.Id);
        Assert.Equal("E11.9", finding.DiagnosisCode);
        Assert.Equal("dr. Mirza Halilović", finding.SpecialistName);
        Assert.Equal(Today, finding.FindingDate);
    }

    [Fact]
    public async Task Create_OnPatientDateOfBirth_Returns201()
    {
        // Granicni slucaj: nalaz na dan rodjenja je dozvoljen
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings", FindingRequest(PatientDateOfBirth));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_EmptyRequest_ReturnsErrorForEveryField()
    {
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings", new { });

        var fields = (await ReadFieldErrorsAsync(response)).Select(x => x.Field).Order().ToArray();
        Assert.Equal(
            new[] { "description", "diagnosis", "diagnosisCode", "findingDate", "specialistName", "specialty" },
            fields);
    }

    [Theory]
    [InlineData("X1")]
    [InlineData("I1")]
    [InlineData("110")]
    [InlineData("E11.123")]
    [InlineData("E11.")]
    public async Task Create_InvalidDiagnosisCode_ReturnsBadRequestOnCode(string code)
    {
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings", FindingRequest(Today, diagnosisCode: code));

        Assert.Equal("diagnosisCode", Assert.Single(await ReadFieldErrorsAsync(response)).Field);
    }

    [Fact]
    public async Task Create_DateInFuture_ReturnsBadRequestOnDate()
    {
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings", FindingRequest(Today.AddDays(1)));

        Assert.Equal("findingDate", Assert.Single(await ReadFieldErrorsAsync(response)).Field);
    }

    [Fact]
    public async Task Create_DateBeforePatientBirth_ReturnsBadRequestOnDate_AndSavesNothing()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();
        var patientId = await CreatePatientAsync(doctor1);

        // Act: dan prije rodjenja - provjera je u handleru (treba datum rodjenja iz baze)
        var response = await doctor1.PostAsJsonAsync($"/Patients/{patientId}/Findings",
            FindingRequest(PatientDateOfBirth.AddDays(-1)));

        // Assert
        Assert.Equal("findingDate", Assert.Single(await ReadFieldErrorsAsync(response)).Field);
        Assert.Empty((await ListAsync(doctor1, patientId)).Items);
    }

    [Fact]
    public async Task Create_OtherDoctorsPatient_ReturnsNotFound()
    {
        var doctor1 = await Doctor1ClientAsync();
        var doctor2PatientId = await AnyDoctor2PatientIdAsync();

        var response = await doctor1.PostAsJsonAsync($"/Patients/{doctor2PatientId}/Findings", FindingRequest(Today));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_Admin_ReturnsForbidden()
    {
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword);

        var response = await admin.PostAsJsonAsync("/Patients/1/Findings", FindingRequest(Today));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_Anonymous_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/Patients/1/Findings", FindingRequest(Today));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
