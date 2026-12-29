using Market.Application.Modules.Dispensings.Queries.List;
using Market.Domain.Entities.Dispensings;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.DispensingTests.IntegrationTests;

/// <summary>Storno (PUT /Dispensings/{id}/cancel) i lista izdavanja (GET /Dispensings).</summary>
[Collection(IntegrationTestCollection.Name)]
public class CancelDispensingIntegrationTests(CustomWebApplicationFactory<Program> factory) : DispensingIntegrationTestBase(factory)
{
    private const string Reason = "Pogrešan lijek";

    // ---------------------------------------------------------------- Pristup i validacija

    [Fact]
    public async Task CancelAndList_WithoutToken_Return401()
    {
        var client = Factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PutAsJsonAsync($"{Url}/1/cancel", new { Reason })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Url)).StatusCode);
    }

    [Theory]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task CancelAndList_NotPharmacist_Return403(string email, string password)
    {
        var client = await Factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync($"{Url}/1/cancel", new { Reason })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Url)).StatusCode);
    }

    [Fact]
    public async Task Cancel_WithoutReasonOrTooLong_Returns400_AndNothingChanges()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var id = await PayAndGetIdAsync(patientId, medicine, 3, 48.00m);
        string[] invalid = ["", "   ", new string('x', DispensingEntity.Constraints.CancellationReasonMaxLength + 1)];

        foreach (var reason in invalid)
            Assert.Equal(HttpStatusCode.BadRequest, (await CancelAsync(id, reason)).StatusCode);

        await AssertStockAsync(medicine, 7);
        Assert.Equal(DispensingStatus.Completed, (await GetAsync(id)).Status);
    }

    [Fact]
    public async Task Cancel_UnknownDispensing_Returns404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await CancelAsync(int.MaxValue)).StatusCode);

    // ---------------------------------------------------------------- Lager i terapija

    [Fact]
    public async Task Cancel_ReturnsBoxesToTheSameBatches()
    {
        // 5 kutija: 2 iz serije s bližim rokom, 3 iz druge
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10), (60, 2), (400, 10));
        var id = await PayAndGetIdAsync(await AddPatientAsync(), medicine, 5, 0m);
        await AssertStockAsync(medicine, 7, 0, 10);

        Assert.Equal(HttpStatusCode.NoContent, (await CancelAsync(id)).StatusCode);

        await AssertStockAsync(medicine, 10, 2, 10);
    }

    [Fact]
    public async Task Cancel_BatchExpiredAndMedicineDeletedMeanwhile_StillReturnsBoxes()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (60, 10));
        var id = await PayAndGetIdAsync(await AddPatientAsync(), medicine, 4, 0m);
        await QueryAsync(async db =>
        {
            var batch = await db.StockBatches.Include(x => x.Medicine).SingleAsync(x => x.MedicineId == medicine.Id);
            batch.ExpiryDate = Today.AddDays(-1);
            batch.Medicine.IsDeleted = true;
            return await db.SaveChangesAsync();
        });

        Assert.Equal(HttpStatusCode.NoContent, (await CancelAsync(id)).StatusCode);

        await AssertStockAsync(medicine, 10);
    }

    [Fact]
    public async Task Cancel_PatientCanPickUpTheSameBoxesAgain()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0, dosage: "1-0-1");
        await DispenseAsync(therapy, 2);
        Assert.Equal(0, (await LookupItemAsync(therapy)).BoxesAllowedNow);

        await CancelAsync((await GetDispensingAsync(therapy)).Id);

        var item = await LookupItemAsync(therapy);
        Assert.Equal((2, 6, 10), (item.BoxesAllowedNow, item.BoxesRemaining, item.AvailableQuantity));
        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 2)).StatusCode);
    }

    // ---------------------------------------------------------------- Povrat novca

    [Fact]
    public async Task Cancel_RefundsInOriginalCurrency_AtOriginalRate()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var id = await PayAndGetIdAsync(patientId, medicine, 3, 48.00m, "EUR", 24.54m);

        // Po današnjem kursu (2) bi se vratilo 24,00 EUR umjesto uplaćenih 24,54
        await WithEurRateAsync(2m, async () =>
            Assert.Equal(HttpStatusCode.NoContent, (await CancelAsync(id)).StatusCode));

        var refund = await GetRefundAsync(id);
        Assert.Equal(("EUR", 24.54m, 48.00m, 1.95583m), (refund!.Currency.Code, refund.Amount, refund.AmountInBam, refund.ExchangeRate));
    }

    [Fact]
    public async Task Cancel_PaidInBam_RefundsInBam()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var id = await PayAndGetIdAsync(patientId, medicine, 3, 48.00m);

        await CancelAsync(id);

        var refund = await GetRefundAsync(id);
        Assert.Equal(("BAM", 48.00m, 48.00m, 1m), (refund!.Currency.Code, refund.Amount, refund.AmountInBam, refund.ExchangeRate));
    }

    [Fact]
    public async Task Cancel_NothingWasPaid_HasNoRefund_ButKeepsWhoWhenAndWhy()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        var id = await PayAndGetIdAsync(await AddPatientAsync(), medicine, 1, 0m);

        Assert.Equal(HttpStatusCode.NoContent, (await CancelAsync(id, $"  {Reason} ")).StatusCode);

        Assert.Null(await GetRefundAsync(id));
        var saved = await GetAsync(id);
        Assert.Equal((DispensingStatus.Cancelled, Reason), (saved.Status, saved.CancellationReason));
        Assert.Equal(CustomWebApplicationFactory<Program>.PharmacistEmail, saved.CancelledBy!.Email);
        Assert.InRange(saved.CancelledAtUtc!.Value, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
    }

    // ---------------------------------------------------------------- Dvostruki storno

    [Fact]
    public async Task Cancel_Twice_Returns409_AndBoxesAndMoneyAreReturnedOnce()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var id = await PayAndGetIdAsync(patientId, medicine, 3, 48.00m);
        await CancelAsync(id);

        await AssertConflictAsync(await CancelAsync(id, "Drugi put"), "već stornirano");

        await AssertStockAsync(medicine, 10);
        Assert.Equal(1, await QueryAsync(db => db.Refunds.CountAsync(x => x.Payment.DispensingId == id)));
        Assert.Equal(Reason, (await GetAsync(id)).CancellationReason);
    }

    [Fact]
    public async Task Cancel_StatusReadBeforeAnotherCancel_CannotBeSaved()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        var id = await PayAndGetIdAsync(await AddPatientAsync(), medicine, 1, 0m);

        await QueryAsync(async db =>
        {
            // Pročitano dok je izdavanje još važilo, a snima se tek poslije tuđeg storna
            var stale = await db.Dispensings.SingleAsync(x => x.Id == id);
            await CancelAsync(id);
            stale.Status = DispensingStatus.Cancelled;

            return await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db.SaveChangesAsync());
        });
    }

    // ---------------------------------------------------------------- Lista

    [Fact]
    public async Task List_ReturnsOnlyThisPatient_NewestFirst_WithPaymentAndCancellation()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var (otherPatientId, otherMedicine) = await AddOffListAsync(16.00m);
        var first = await PayAndGetIdAsync(patientId, medicine, 3, 48.00m, "EUR", 24.54m);
        var second = await PayAndGetIdAsync(patientId, medicine, 1, 16.00m);
        await PayAndGetIdAsync(otherPatientId, otherMedicine, 1, 16.00m);
        await CancelAsync(first);

        var items = await ListAsync(patientId);

        Assert.Equal([second, first], items.Select(x => x.Id));
        Assert.Equal((DispensingStatus.Completed, "BAM", 16.00m), (items[0].Status, items[0].Payment!.CurrencyCode, items[0].Payment!.Amount));
        Assert.Null(items[0].Cancellation);
        Assert.Equal(
            (DispensingStatus.Cancelled, "EUR", 24.54m, 1.95583m),
            (items[1].Status, items[1].Payment!.CurrencyCode, items[1].Payment!.Amount, items[1].Payment!.ExchangeRate));
        Assert.Equal((Reason, items[1].PharmacistName), (items[1].Cancellation!.Reason, items[1].Cancellation!.CancelledByName));
        var item = Assert.Single(items[1].Items);
        Assert.Equal((medicine.Name, "S0", 3), (item.MedicineName, item.BatchNumber, item.Quantity));
    }

    [Fact]
    public async Task List_ShowsMedicineDeletedLater_AndNoPaymentForZeroAmount()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        var patientId = await AddPatientAsync();
        await PayAndGetIdAsync(patientId, medicine, 1, 0m);
        await QueryAsync(async db =>
        {
            db.Remove((await db.Medicines.FindAsync(medicine.Id))!);
            return await db.SaveChangesAsync();
        });

        var dispensing = Assert.Single(await ListAsync(patientId));

        Assert.Null(dispensing.Payment);
        Assert.Equal(medicine.Name, Assert.Single(dispensing.Items).MedicineName);
    }

    // ---------------------------------------------------------------- Pomoćne metode

    private async Task<HttpResponseMessage> CancelAsync(int id, string reason = Reason) =>
        await (await PharmacistAsync()).PutAsJsonAsync($"{Url}/{id}/cancel", new { Reason = reason });

    private async Task<int> PayAndGetIdAsync(
        int patientId, MedicineEntity medicine, int boxes, decimal expectedToPay, string? currency = null, decimal? expectedAmount = null)
    {
        var response = await PayAsync(patientId, medicine, boxes, expectedToPay, currency, expectedAmount);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
    }

    private Task<DispensingEntity> GetAsync(int id) =>
        QueryAsync(db => db.Dispensings.AsNoTracking().Include(x => x.CancelledBy).SingleAsync(x => x.Id == id));

    private Task<RefundEntity?> GetRefundAsync(int dispensingId) => QueryAsync(db => db.Refunds
        .AsNoTracking()
        .Include(x => x.Currency)
        .SingleOrDefaultAsync(x => x.Payment.DispensingId == dispensingId));

    private async Task<List<ListDispensingsQueryDto>> ListAsync(int patientId) =>
        (await (await PharmacistAsync()).GetFromJsonAsync<PageDto>($"{Url}?PatientId={patientId}"))!.Items;

    private sealed record PageDto(List<ListDispensingsQueryDto> Items);
}
