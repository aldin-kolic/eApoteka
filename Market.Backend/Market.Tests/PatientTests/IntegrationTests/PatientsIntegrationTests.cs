using Market.Application.Common;
using Market.Application.Modules.Patients.Queries.GetById;
using Market.Application.Modules.Patients.Queries.JmbgAvailable;
using Market.Application.Modules.Patients.Queries.List;
using Market.Domain.Entities.Patients;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.PatientTests.IntegrationTests;

/// <summary>
/// Pacijenti doktora (/Patients): doktor vidi i mijenja samo svoje pacijente,
/// JMBG je jedinstven u cijeloj bazi, /Patients/jmbg-available vraca samo da/ne.
/// Testovi dijele istu InMemory bazu (seed: doctor1 i doctor2 po 5 pacijenata),
/// zato novi pacijenti dobijaju jedinstven JMBG (NewJmbg), a testovi ne ocekuju tacan broj pacijenata.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PatientsIntegrationTests
{
    private const string Doctor1Email = "doctor1@eapoteka.local";
    private const string Doctor2Email = "doctor2@eapoteka.local";
    private const string DoctorPassword = "Doctor123!";

    // Brojac za NewJmbg: svaki poziv daje drugi redni broj (BBB), pa se JMBG-ovi ne ponavljaju
    private static int _jmbgCounter;

    private readonly CustomWebApplicationFactory<Program> _factory;

    public PatientsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> Doctor1ClientAsync() => _factory.GetAuthenticatedClientAsync(Doctor1Email, DoctorPassword);

    private Task<HttpClient> Doctor2ClientAsync() => _factory.GetAuthenticatedClientAsync(Doctor2Email, DoctorPassword);

    /// <summary>
    /// Ispravan JMBG za 01.01.1985, region 19 (seed ne koristi taj region), s novim rednim brojem.
    /// Redni broj za koji kontrolna cifra ispada 10 (JMBG ne postoji) se preskace.
    /// </summary>
    private static (string Jmbg, DateOnly DateOfBirth) NewJmbg()
    {
        var dateOfBirth = new DateOnly(1985, 1, 1);
        while (true)
        {
            var serial = Interlocked.Increment(ref _jmbgCounter);
            var first12 = $"0101985" + "19" + serial.ToString("D3");
            for (var control = 0; control <= 9; control++)
            {
                var jmbg = first12 + control;
                if (Jmbg.IsValid(jmbg))
                    return (jmbg, dateOfBirth);
            }
        }
    }

    private static object PatientRequest(
        string jmbg,
        DateOnly dateOfBirth,
        string firstName = "Test",
        string lastName = "Pacijent",
        string? phone = null,
        string? address = null,
        string? city = "Mostar") => new
    {
        Jmbg = jmbg,
        FirstName = firstName,
        LastName = lastName,
        DateOfBirth = dateOfBirth,
        Phone = phone,
        Address = address,
        City = city
    };

    /// <summary>Doktor 1 doda novog pacijenta i vrati njegov Id.</summary>
    private async Task<int> CreatePatientAsDoctor1Async(string jmbg, DateOnly dateOfBirth)
    {
        var doctor1 = await Doctor1ClientAsync();
        var response = await doctor1.PostAsJsonAsync("/Patients", PatientRequest(jmbg, dateOfBirth));
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CreatedIdDto>();
        return created!.Id;
    }

    private static async Task<List<ListPatientsQueryDto>> ListAllAsync(HttpClient client, string query = "")
    {
        var page = await client.GetFromJsonAsync<PageResult<ListPatientsQueryDto>>($"/Patients?Paging.PageSize=100{query}");
        return page!.Items.ToList();
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        return error!.Message;
    }

    private sealed class CreatedIdDto
    {
        public int Id { get; set; }
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_EachDoctor_SeesOnlyOwnPatients()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();
        var doctor2 = await Doctor2ClientAsync();

        // Act
        var doctor1Ids = (await ListAllAsync(doctor1)).Select(x => x.Id).ToList();
        var doctor2Ids = (await ListAllAsync(doctor2)).Select(x => x.Id).ToList();

        // Assert: oba imaju pacijente iz seeda, a nijedan pacijent nije u obje liste
        Assert.NotEmpty(doctor1Ids);
        Assert.NotEmpty(doctor2Ids);
        Assert.Empty(doctor1Ids.Intersect(doctor2Ids));
    }

    [Fact]
    public async Task List_Search_ReturnsOnlyMatchingPatients()
    {
        // Arrange
        var doctor1 = await Doctor1ClientAsync();

        // Act: mala slova, a grad je u bazi "Sarajevo"
        var patients = await ListAllAsync(doctor1, "&Search=sarajevo");

        // Assert
        Assert.NotEmpty(patients);
        Assert.All(patients, x => Assert.Equal("Sarajevo", x.City));
    }

    [Theory]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    public async Task List_NotDoctor_ReturnsForbidden(string email, string password)
    {
        // Arrange: admin i farmaceut nemaju pristup kartonima
        var client = await _factory.GetAuthenticatedClientAsync(email, password);

        // Act
        var response = await client.GetAsync("/Patients");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_Anonymous_ReturnsUnauthorized()
    {
        // Act
        var response = await _factory.CreateClient().GetAsync("/Patients");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------------------------------------------------------------- Detalji

    [Fact]
    public async Task GetById_OtherDoctorsPatient_ReturnsNotFound()
    {
        // Arrange: Id pacijenta koji pripada doktoru 2
        var doctor2 = await Doctor2ClientAsync();
        var otherPatientId = (await ListAllAsync(doctor2)).First().Id;
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var response = await doctor1.GetAsync($"/Patients/{otherPatientId}");

        // Assert: isti odgovor kao za nepostojeceg (ne otkrivamo da postoji)
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------------------------------------------------------------- Dodavanje

    [Fact]
    public async Task Create_Valid_Returns201AndPatientBelongsToLoggedInDoctor()
    {
        // Arrange
        var (jmbg, dateOfBirth) = NewJmbg();
        var doctor1 = await Doctor1ClientAsync();

        // Act: razmaci oko imena, prazan telefon i adresa
        var response = await doctor1.PostAsJsonAsync("/Patients",
            PatientRequest(jmbg, dateOfBirth, firstName: "  Amar  ", phone: "   ", address: ""));

        // Assert: 201 + Location na novog pacijenta
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!;
        Assert.EndsWith($"/Patients/{created.Id}", response.Headers.Location!.ToString());

        // doktor 1 ga vidi, sa sredjenim podacima
        var patient = (await doctor1.GetFromJsonAsync<GetPatientByIdQueryDto>($"/Patients/{created.Id}"))!;
        Assert.Equal(jmbg, patient.Jmbg);
        Assert.Equal("Amar", patient.FirstName);     // Trim
        Assert.Equal(dateOfBirth, patient.DateOfBirth);
        Assert.Null(patient.Phone);                   // "" -> null
        Assert.Null(patient.Address);

        // doktor 2 ga ne vidi: DoctorId je uzet iz tokena doktora 1
        var doctor2 = await Doctor2ClientAsync();
        var doctor2Response = await doctor2.GetAsync($"/Patients/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, doctor2Response.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidControlDigit_ReturnsBadRequest()
    {
        // Arrange: ispravan JMBG s promijenjenom zadnjom cifrom
        var (jmbg, dateOfBirth) = NewJmbg();
        var wrongControl = (jmbg[12] - '0' + 1) % 10;
        var invalidJmbg = jmbg[..12] + wrongControl;
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var response = await doctor1.PostAsJsonAsync("/Patients", PatientRequest(invalidJmbg, dateOfBirth));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("JMBG nije ispravan.", await ReadErrorMessageAsync(response));
    }

    [Fact]
    public async Task Create_DateOfBirthDoesNotMatchJmbg_ReturnsBadRequest()
    {
        // Arrange
        var (jmbg, dateOfBirth) = NewJmbg();
        var doctor1 = await Doctor1ClientAsync();

        // Act: dan kasnije od datuma u JMBG-u
        var response = await doctor1.PostAsJsonAsync("/Patients", PatientRequest(jmbg, dateOfBirth.AddDays(1)));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Datum rođenja ne odgovara JMBG-u.", await ReadErrorMessageAsync(response));
    }

    [Fact]
    public async Task Create_JmbgOfOtherDoctorsPatient_ReturnsConflict()
    {
        // Arrange: JMBG pacijenta koji pripada doktoru 2
        var doctor2 = await Doctor2ClientAsync();
        var otherPatient = (await ListAllAsync(doctor2)).First();
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var response = await doctor1.PostAsJsonAsync("/Patients",
            PatientRequest(otherPatient.Jmbg, otherPatient.DateOfBirth));

        // Assert: JMBG je jedinstven u cijeloj bazi; poruka ne otkriva ciji je pacijent
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Pacijent s ovim JMBG-om već postoji.", await ReadErrorMessageAsync(response));
    }

    // ---------------------------------------------------------------- Izmjena

    [Fact]
    public async Task Update_OwnPatient_Returns204AndChangesData()
    {
        // Arrange
        var (jmbg, dateOfBirth) = NewJmbg();
        var id = await CreatePatientAsDoctor1Async(jmbg, dateOfBirth);
        var doctor1 = await Doctor1ClientAsync();

        // Act: isti JMBG (ne smije se "sudariti" sam sa sobom), novi telefon i grad
        var response = await doctor1.PutAsJsonAsync($"/Patients/{id}",
            PatientRequest(jmbg, dateOfBirth, phone: "061 111 222", city: "  Zenica  "));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var patient = (await doctor1.GetFromJsonAsync<GetPatientByIdQueryDto>($"/Patients/{id}"))!;
        Assert.Equal("061 111 222", patient.Phone);
        Assert.Equal("Zenica", patient.City);
    }

    [Fact]
    public async Task Update_OtherDoctorsPatient_ReturnsNotFound()
    {
        // Arrange: pacijent doktora 1, mijenja ga doktor 2
        var (jmbg, dateOfBirth) = NewJmbg();
        var id = await CreatePatientAsDoctor1Async(jmbg, dateOfBirth);
        var doctor2 = await Doctor2ClientAsync();

        // Act
        var response = await doctor2.PutAsJsonAsync($"/Patients/{id}",
            PatientRequest(jmbg, dateOfBirth, firstName: "Promijenjeno"));

        // Assert: 404, a podaci ostaju isti
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var doctor1 = await Doctor1ClientAsync();
        var patient = (await doctor1.GetFromJsonAsync<GetPatientByIdQueryDto>($"/Patients/{id}"))!;
        Assert.Equal("Test", patient.FirstName);
    }

    [Fact]
    public async Task Update_JmbgOfAnotherPatient_ReturnsConflict()
    {
        // Arrange: dva nova pacijenta doktora 1
        var (firstJmbg, firstDate) = NewJmbg();
        var (secondJmbg, secondDate) = NewJmbg();
        await CreatePatientAsDoctor1Async(firstJmbg, firstDate);
        var secondId = await CreatePatientAsDoctor1Async(secondJmbg, secondDate);
        var doctor1 = await Doctor1ClientAsync();

        // Act: drugom upisi JMBG prvog
        var response = await doctor1.PutAsJsonAsync($"/Patients/{secondId}", PatientRequest(firstJmbg, firstDate));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ---------------------------------------------------------------- Provjera JMBG-a

    [Fact]
    public async Task JmbgAvailable_NewJmbg_ReturnsTrue()
    {
        // Arrange
        var (jmbg, _) = NewJmbg();
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var result = await doctor1.GetFromJsonAsync<JmbgAvailableQueryDto>($"/Patients/jmbg-available?jmbg={jmbg}");

        // Assert
        Assert.True(result!.Available);
    }

    [Fact]
    public async Task JmbgAvailable_JmbgOfOtherDoctorsPatient_ReturnsFalse()
    {
        // Arrange: provjera ide kroz cijelu bazu, ne samo kroz pacijente ovog doktora
        var doctor2 = await Doctor2ClientAsync();
        var otherPatient = (await ListAllAsync(doctor2)).First();
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var result = await doctor1.GetFromJsonAsync<JmbgAvailableQueryDto>(
            $"/Patients/jmbg-available?jmbg={otherPatient.Jmbg}");

        // Assert
        Assert.False(result!.Available);
    }

    [Fact]
    public async Task JmbgAvailable_ExcludeOwnId_ReturnsTrue()
    {
        // Arrange: kod izmjene forma salje Id pacijenta kojeg uredjuje
        var (jmbg, dateOfBirth) = NewJmbg();
        var id = await CreatePatientAsDoctor1Async(jmbg, dateOfBirth);
        var doctor1 = await Doctor1ClientAsync();

        // Act
        var withoutExclude = await doctor1.GetFromJsonAsync<JmbgAvailableQueryDto>(
            $"/Patients/jmbg-available?jmbg={jmbg}");
        var withExclude = await doctor1.GetFromJsonAsync<JmbgAvailableQueryDto>(
            $"/Patients/jmbg-available?jmbg={jmbg}&excludeId={id}");

        // Assert
        Assert.False(withoutExclude!.Available);
        Assert.True(withExclude!.Available);
    }
}
