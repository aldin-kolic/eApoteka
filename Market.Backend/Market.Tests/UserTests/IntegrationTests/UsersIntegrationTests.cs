using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Auth.Queries.GetMe;
using Market.Application.Modules.Users;
using Market.Application.Modules.Users.Queries.List;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.UserTests.IntegrationTests;

/// <summary>
/// Upravljanje korisnicima (admin): lista, dodavanje, izmjena, ukidanje i vracanje pristupa.
/// Testovi dijele istu InMemory bazu: seed nalozi se samo citaju, a sve sto se mijenja
/// (uloga, ukidanje pristupa) radi se na NOVOM korisniku kojeg test sam napravi.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class UsersIntegrationTests
{
    private const string Password = "Lozinka123";
    private const string Doctor1Email = "doctor1@eapoteka.local"; // u seedu ima pacijente

    private readonly CustomWebApplicationFactory<Program> _factory;

    public UsersIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static string NewEmail() => $"user-{Guid.NewGuid():N}@test.local";

    private Task<HttpClient> AdminClientAsync() => _factory.GetAuthenticatedClientAsync();

    private HttpClient ClientWithToken(string accessToken)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    /// <summary>
    /// Admin kreira novog korisnika s datom ulogom (lozinka <see cref="Password"/>) i vraca njegov Id i email.
    /// </summary>
    private async Task<(int Id, string Email)> CreateUserAsync(UserRole role)
    {
        var email = NewEmail();
        var admin = await AdminClientAsync();

        var response = await admin.PostAsJsonAsync("/Users", new
        {
            Firstname = "Test",
            Lastname = "Korisnik",
            Email = email,
            Password,
            Role = role.ToString()
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CreatedDto>();
        return (created!.Id, email);
    }

    private sealed class CreatedDto
    {
        public int Id { get; init; }
    }

    private Task<HttpResponseMessage> LoginAsync(string email) =>
        _factory.CreateClient().PostAsJsonAsync("api/auth/login", new { Email = email, Password });

    private async Task<string> LoginAndGetTokenAsync(string email)
    {
        var response = await LoginAsync(email);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tokens = await response.Content.ReadFromJsonAsync<LoginCommandDto>();
        return tokens!.AccessToken;
    }

    /// <summary>
    /// Id seed korisnika po emailu (preko liste, kao sto bi to uradio frontend).
    /// </summary>
    private async Task<int> GetUserIdAsync(string email)
    {
        var admin = await AdminClientAsync();
        var result = await admin.GetFromJsonAsync<PageResult<ListUsersQueryDto>>($"/Users?Search={email}");
        return result!.Items.Single(u => u.Email == email).Id;
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        return error!.Message;
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_AsAdmin_ReturnsSeededUsers()
    {
        // Arrange
        var client = await AdminClientAsync();

        // Act
        var result = await client.GetFromJsonAsync<PageResult<ListUsersQueryDto>>("/Users");

        // Assert: >= jer drugi testovi u istoj bazi dodaju korisnike
        Assert.NotNull(result);
        Assert.True(result.TotalItems >= 10);
    }

    [Fact]
    public async Task List_FilterByRoleDoctor_ReturnsOnlyDoctors()
    {
        // Arrange
        var client = await AdminClientAsync();

        // Act
        var result = await client.GetFromJsonAsync<PageResult<ListUsersQueryDto>>("/Users?Role=Doctor&PageSize=100");

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, u => Assert.Equal(UserRole.Doctor, u.Role));
        Assert.Contains(result.Items, u => u.Email == Doctor1Email);
    }

    [Fact]
    public async Task List_AsPharmacist_Returns403()
    {
        // Arrange
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.PharmacistEmail,
            CustomWebApplicationFactory<Program>.PharmacistPassword);

        // Act
        var response = await client.GetAsync("/Users");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------------------------------------------------------------- Dodavanje

    [Fact]
    public async Task Create_Doctor_CanLoginAndIsDoctor()
    {
        // Arrange + Act
        var (_, email) = await CreateUserAsync(UserRole.Doctor);
        var token = await LoginAndGetTokenAsync(email);
        var me = await ClientWithToken(token).GetFromJsonAsync<GetMeQueryDto>("api/auth/me");

        // Assert: tacno jedna uloga
        Assert.NotNull(me);
        Assert.True(me.IsDoctor);
        Assert.False(me.IsAdmin || me.IsPharmacist || me.IsPatient);
    }

    [Fact]
    public async Task Create_DuplicateEmail_Returns409()
    {
        // Arrange: seed nalog, drugacija velika/mala slova
        var admin = await AdminClientAsync();

        // Act
        var response = await admin.PostAsJsonAsync("/Users", new
        {
            Firstname = "Test",
            Lastname = "Korisnik",
            Email = "DOCTOR1@eapoteka.local",
            Password,
            Role = "Doctor"
        });

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ---------------------------------------------------------------- Izmjena

    [Fact]
    public async Task Update_OwnRole_Returns409()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var adminId = await GetUserIdAsync(CustomWebApplicationFactory<Program>.AdminEmail);

        // Act
        var response = await admin.PutAsJsonAsync($"/Users/{adminId}", new
        {
            Firstname = "Admin",
            Lastname = "Admin",
            Email = CustomWebApplicationFactory<Program>.AdminEmail,
            Role = "Doctor"
        });

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Ne možete promijeniti svoju ulogu.", await ReadErrorMessageAsync(response));
    }

    [Fact]
    public async Task Update_RoleOfDoctorWithPatients_Returns409()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var doctorId = await GetUserIdAsync(Doctor1Email);

        // Act
        var response = await admin.PutAsJsonAsync($"/Users/{doctorId}", new
        {
            Firstname = "Amra",
            Lastname = "Hodžić",
            Email = Doctor1Email,
            Role = "Pharmacist"
        });

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Doktoru koji ima pacijente ne može se promijeniti uloga.", await ReadErrorMessageAsync(response));
    }

    // ---------------------------------------------------------------- Ukidanje i vracanje pristupa

    [Fact]
    public async Task Disable_User_CannotLogin_AndOldTokenIs401()
    {
        // Arrange: novi korisnik, prijavljen
        var (id, email) = await CreateUserAsync(UserRole.Pharmacist);
        var oldToken = await LoginAndGetTokenAsync(email);
        var admin = await AdminClientAsync();

        // Act
        var response = await admin.PutAsync($"/Users/{id}/disable", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // vec prijavljen uredjaj je odmah izbacen
        var me = await ClientWithToken(oldToken).GetAsync("api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);

        // i nova prijava je odbijena
        var login = await LoginAsync(email);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Disable_Self_Returns409()
    {
        // Arrange
        var admin = await AdminClientAsync();
        var adminId = await GetUserIdAsync(CustomWebApplicationFactory<Program>.AdminEmail);

        // Act
        var response = await admin.PutAsync($"/Users/{adminId}/disable", null);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Ne možete ukinuti pristup sebi.", await ReadErrorMessageAsync(response));
    }

    [Fact]
    public async Task Enable_User_CanLoginAgain()
    {
        // Arrange: novi korisnik, prijavljen, pa mu je ukinut pristup
        var (id, email) = await CreateUserAsync(UserRole.Patient);
        var oldToken = await LoginAndGetTokenAsync(email);
        var admin = await AdminClientAsync();
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsync($"/Users/{id}/disable", null)).StatusCode);

        // Act
        var response = await admin.PutAsync($"/Users/{id}/enable", null);

        // Assert: prijava ponovo radi, sa starom lozinkom
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var newToken = await LoginAndGetTokenAsync(email);
        var me = await ClientWithToken(newToken).GetAsync("api/auth/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);

        // ali token izdat PRIJE ukidanja ne ozivljava (Disable je odjavio sve uredjaje)
        var old = await ClientWithToken(oldToken).GetAsync("api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, old.StatusCode);
    }
}
