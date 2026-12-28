using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;

namespace Market.Tests.TherapyTests.IntegrationTests;

/// <summary>Preuzimanje PDF-a (GET /Therapies/{id}/pdf): samo pacijentov doktor i sam pacijent.</summary>
[Collection(IntegrationTestCollection.Name)]
public class TherapyPdfIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string PatientPassword = "Patient123!";
    private const string DoctorPassword = "Doctor123!";

    /// <summary>Terapija iz seeda: pacijent patient1, njegov doktor doctor1.</summary>
    private async Task<int> TherapyIdAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await db.Therapies
            .Where(x => x.Patient.User!.Email == "patient1@eapoteka.local" && x.Patient.Doctor.Email == "doctor1@eapoteka.local")
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .FirstAsync();
    }

    [Fact]
    public async Task GetPdf_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().GetAsync($"/Therapies/{await TherapyIdAsync()}/pdf");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("doctor1@eapoteka.local", DoctorPassword)]
    [InlineData("patient1@eapoteka.local", PatientPassword)]
    public async Task GetPdf_PatientOrTheirDoctor_ReturnsPdfFile(string email, string password)
    {
        var id = await TherapyIdAsync();
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        var response = await client.GetAsync($"/Therapies/{id}/pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal($"terapija-{id}.pdf", response.Content.Headers.ContentDisposition!.FileName);
        var content = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF", Encoding.ASCII.GetString(content, 0, 4));
    }

    [Theory]
    [InlineData("doctor2@eapoteka.local", DoctorPassword)]
    [InlineData("patient2@eapoteka.local", PatientPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task GetPdf_AnyoneElse_Returns404(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        var response = await client.GetAsync($"/Therapies/{await TherapyIdAsync()}/pdf");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPdf_UnknownTherapy_Returns404()
    {
        var client = await factory.GetAuthenticatedClientAsync("doctor1@eapoteka.local", DoctorPassword);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/Therapies/999999/pdf")).StatusCode);
    }
}
