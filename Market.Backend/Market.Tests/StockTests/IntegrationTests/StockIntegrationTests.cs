using Market.Application.Abstractions;
using Market.Application.Common;
using Market.Application.Modules.Stock.Queries.ListBatches;
using Market.Application.Modules.Stock.Queries.ListMedicines;
using Market.Domain.Entities.Medicines;
using Market.Shared.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.StockTests.IntegrationTests;

/// <summary>
/// Lager (/Stock): samo farmaceut; lista serija s filterima, stanje po lijeku i nova serija.
/// Testovi dijele istu InMemory bazu, zato svaki test napravi svoj lijek i gleda samo njega.
/// Istekle i prazne serije ne mogu nastati preko API-ja, pa se upisuju direktno u bazu.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class StockIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private Task<HttpClient> PharmacistAsync() => factory.GetAuthenticatedClientAsync(
        CustomWebApplicationFactory<Program>.PharmacistEmail,
        CustomWebApplicationFactory<Program>.PharmacistPassword);

    /// <summary>Doda lijek (minimum 10) sa zadanim serijama i vrati ga.</summary>
    private async Task<MedicineEntity> AddMedicineAsync(params (string Number, DateOnly Expiry, int Available)[] batches)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var medicine = new MedicineEntity
        {
            Name = $"Test lager {Guid.NewGuid():N}",
            AtcCode = "A01AA01",
            Form = "tableta",
            Manufacturer = "Test",
            PackageSize = 10,
            Price = 5m,
            MinStockLevel = 10,
            StockBatches = batches.Select(b => new StockBatchEntity
            {
                BatchNumber = b.Number,
                ExpiryDate = b.Expiry,
                QuantityReceived = 50,
                QuantityAvailable = b.Available
            }).ToList()
        };
        db.Medicines.Add(medicine);
        await db.SaveChangesAsync(CancellationToken.None);
        return medicine;
    }

    /// <summary>Postavka iz baze (testovi za postavke je mogu promijeniti).</summary>
    private async Task<int> WarningDaysAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        return await db.AppSettings.Select(x => x.ExpiryWarningDays).FirstAsync();
    }

    private static async Task<string[]> BatchNumbersAsync(HttpClient client, int medicineId, string query = "")
    {
        var page = await client.GetFromJsonAsync<PageResult<ListStockBatchesQueryDto>>($"/Stock/batches?medicineId={medicineId}&{query}");
        return page!.Items.Select(x => x.BatchNumber).ToArray();
    }

    private static async Task<ListStockMedicinesQueryDto> StockOfAsync(HttpClient client, MedicineEntity medicine)
    {
        var page = await client.GetFromJsonAsync<PageResult<ListStockMedicinesQueryDto>>($"/Stock/medicines?search={medicine.Name}");
        return Assert.Single(page!.Items);
    }

    private static object BatchRequest(int medicineId, string batchNumber = "NOVA-1", int daysFromToday = 365, int quantity = 20) => new
    {
        MedicineId = medicineId,
        BatchNumber = batchNumber,
        ExpiryDate = Today.AddDays(daysFromToday),
        Quantity = quantity
    };

    // ---------------------------------------------------------------- Pristup

    [Theory]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task Stock_NotPharmacist_Returns403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/Stock/batches")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/Stock/medicines")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/Stock/batches", BatchRequest(1))).StatusCode);
    }

    [Fact]
    public async Task Stock_WithoutToken_Returns401()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/Stock/batches")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/Stock/medicines")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/Stock/batches", BatchRequest(1))).StatusCode);
    }

    // ---------------------------------------------------------------- Lista serija

    [Fact]
    public async Task ListBatches_ReturnsEarliestExpiryFirst_AndHidesEmptyByDefault()
    {
        var medicine = await AddMedicineAsync(
            ("KASNA", Today.AddDays(500), 5),
            ("PRAZNA", Today.AddDays(300), 0),
            ("RANA", Today.AddDays(200), 5));
        var client = await PharmacistAsync();

        Assert.Equal(["RANA", "KASNA"], await BatchNumbersAsync(client, medicine.Id));
        Assert.Equal(["RANA", "PRAZNA", "KASNA"], await BatchNumbersAsync(client, medicine.Id, "onlyAvailable=false"));
    }

    [Fact]
    public async Task ListBatches_ExpiryStatus_RespectsBoundaryDays()
    {
        var warningDays = await WarningDaysAsync();
        var medicine = await AddMedicineAsync(
            ("JUCER", Today.AddDays(-1), 5),
            ("DANAS", Today, 5),
            ("ZADNJI", Today.AddDays(warningDays), 5),
            ("POSLIJE", Today.AddDays(warningDays + 1), 5));
        var client = await PharmacistAsync();

        Assert.Equal(["JUCER"], await BatchNumbersAsync(client, medicine.Id, "expiryStatus=Expired"));
        Assert.Equal(["DANAS", "ZADNJI"], await BatchNumbersAsync(client, medicine.Id, "expiryStatus=Expiring"));

        var page = await client.GetFromJsonAsync<PageResult<ListStockBatchesQueryDto>>($"/Stock/batches?medicineId={medicine.Id}");
        Assert.Equal([true, false, false, false], page!.Items.Select(x => x.IsExpired).ToArray());
        Assert.Equal([false, true, true, false], page.Items.Select(x => x.IsExpiringSoon).ToArray());
    }

    // ---------------------------------------------------------------- Stanje po lijeku

    [Fact]
    public async Task ListMedicines_WithoutBatches_ReturnsZeroAndBelowMinimum()
    {
        var medicine = await AddMedicineAsync();

        var stock = await StockOfAsync(await PharmacistAsync(), medicine);

        Assert.Equal(0, stock.TotalAvailable);
        Assert.Equal(0, stock.ExpiredQuantity);
        Assert.True(stock.BelowMinimum);
        Assert.Null(stock.NearestExpiry);
        Assert.False(stock.IsExpiringSoon);
    }

    [Fact]
    public async Task ListMedicines_ExpiredIsNotInTotal_AndNearestExpirySkipsExpiredAndEmpty()
    {
        var medicine = await AddMedicineAsync(
            ("ISTEKLA", Today.AddDays(-10), 7),
            ("PRAZNA", Today.AddDays(400), 0),
            ("A", Today.AddDays(600), 4),
            ("B", Today.AddDays(500), 6));

        var stock = await StockOfAsync(await PharmacistAsync(), medicine);

        Assert.Equal(10, stock.TotalAvailable);
        Assert.Equal(7, stock.ExpiredQuantity);
        Assert.False(stock.BelowMinimum); // tacno na minimumu (10) nije ispod
        Assert.Equal(Today.AddDays(500), stock.NearestExpiry);
    }

    [Fact]
    public async Task ListMedicines_OnlyBelowMinimum_FiltersMedicines()
    {
        var low = await AddMedicineAsync(("A", Today.AddDays(500), 9));
        var enough = await AddMedicineAsync(("A", Today.AddDays(500), 10));
        var client = await PharmacistAsync();

        var lowPage = await client.GetFromJsonAsync<PageResult<ListStockMedicinesQueryDto>>($"/Stock/medicines?onlyBelowMinimum=true&search={low.Name}");
        var enoughPage = await client.GetFromJsonAsync<PageResult<ListStockMedicinesQueryDto>>($"/Stock/medicines?onlyBelowMinimum=true&search={enough.Name}");

        Assert.Single(lowPage!.Items);
        Assert.Empty(enoughPage!.Items);
    }

    [Fact]
    public async Task ListMedicines_ByMedicineId_ReturnsOnlyThatMedicine()
    {
        var medicine = await AddMedicineAsync();
        await AddMedicineAsync();
        var client = await PharmacistAsync();

        var page = await client.GetFromJsonAsync<PageResult<ListStockMedicinesQueryDto>>($"/Stock/medicines?medicineId={medicine.Id}");

        Assert.Equal(medicine.Id, Assert.Single(page!.Items).MedicineId);
    }

    // ---------------------------------------------------------------- Nova serija

    [Fact]
    public async Task CreateBatch_Valid_Returns201_AndIsVisibleInListAndTotal()
    {
        var medicine = await AddMedicineAsync(("STARA", Today.AddDays(500), 5));
        var client = await PharmacistAsync();

        var response = await client.PostAsJsonAsync("/Stock/batches", BatchRequest(medicine.Id, " nova-1 ", daysFromToday: 1, quantity: 20));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var page = await client.GetFromJsonAsync<PageResult<ListStockBatchesQueryDto>>($"/Stock/batches?medicineId={medicine.Id}");
        var created = page!.Items.First();
        Assert.Equal("NOVA-1", created.BatchNumber); // Trim + velika slova
        Assert.Equal(20, created.QuantityReceived);
        Assert.Equal(20, created.QuantityAvailable);
        Assert.Equal(25, (await StockOfAsync(client, medicine)).TotalAvailable);
    }

    [Fact]
    public async Task CreateBatch_Duplicate_Returns409_ButOtherMedicineIsAllowed()
    {
        var medicine = await AddMedicineAsync(("DUPLA-1", Today.AddDays(500), 5));
        var other = await AddMedicineAsync();
        var client = await PharmacistAsync();

        var duplicate = await client.PostAsJsonAsync("/Stock/batches", BatchRequest(medicine.Id, " dupla-1 "));
        var otherMedicine = await client.PostAsJsonAsync("/Stock/batches", BatchRequest(other.Id, "DUPLA-1"));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherMedicine.StatusCode);
    }

    [Fact]
    public async Task CreateBatch_UnknownMedicine_Returns404()
    {
        var client = await PharmacistAsync();

        var response = await client.PostAsJsonAsync("/Stock/batches", BatchRequest(999_999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("   ", 365, 20, "batchNumber")]
    [InlineData("X-1", 0, 20, "expiryDate")]
    [InlineData("X-1", -1, 20, "expiryDate")]
    [InlineData("X-1", 365, 0, "quantity")]
    [InlineData("X-1", 365, 100_001, "quantity")]
    public async Task CreateBatch_Invalid_Returns400OnField(string batchNumber, int daysFromToday, int quantity, string field)
    {
        var medicine = await AddMedicineAsync();
        var client = await PharmacistAsync();

        var response = await client.PostAsJsonAsync("/Stock/batches", BatchRequest(medicine.Id, batchNumber, daysFromToday, quantity));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal(field, Assert.Single(error!.Errors!).Field, ignoreCase: true);
    }
}
