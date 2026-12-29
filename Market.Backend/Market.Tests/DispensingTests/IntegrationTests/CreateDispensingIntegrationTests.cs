using Market.Application.Modules.Stock.Queries.ListMedicines;
using Market.Application.Modules.Therapies.Queries.Lookup;
using Market.Domain.Entities.Dispensings;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Therapies;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.DispensingTests.IntegrationTests;

/// <summary>
/// Izdavanje (POST /Dispensings). Svaki test ima svog pacijenta i svoje lijekove, pa ne zavisi od ostalih.
/// Istovremena izdavanja se ovdje ne testiraju: InMemory baza ne mijenja RowVersion.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class CreateDispensingIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Url = "/Dispensings";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // ---------------------------------------------------------------- Pristup i validacija

    [Fact]
    public async Task Create_WithoutToken_Returns401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().PostAsJsonAsync(Url, new { })).StatusCode);

    [Theory]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task Create_NotPharmacist_Returns403(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(Url, new { })).StatusCode);
    }

    [Fact]
    public async Task Create_InvalidRequest_Returns400()
    {
        object[] invalid =
        [
            new { ExpectedToPay = 0, PatientId = 1 }, // nijedan lijek
            new { ExpectedToPay = 0, PatientId = 1, TherapyId = 1, TherapyItems = new[] { Item(1, 0) } },
            new { ExpectedToPay = 0, PatientId = 1, TherapyId = 1, TherapyItems = new[] { Item(1, 1), Item(1, 1) } },
            new { ExpectedToPay = 0, PatientId = 1, TherapyItems = new[] { Item(1, 1) } }, // bez terapije
            new { ExpectedToPay = 0, PatientId = 1, TherapyId = 1, OffListItems = new[] { OffList(1, 1) } }, // terapija bez stavki
            new { ExpectedToPay = 0, PatientId = 1, OffListItems = new[] { OffList(1, 1, prescription: false) } },
            new { PatientId = 1, OffListItems = new[] { OffList(1, 1) } }, // bez iznosa
            new { ExpectedToPay = -1, PatientId = 1, OffListItems = new[] { OffList(1, 1) } },
            new { ExpectedToPay = 0, PatientId = 1, OffListItems = new[] { OffList(1, 1) }, PaymentCurrency = "USD", ExpectedPaymentAmount = 0 },
            new { ExpectedToPay = 0, PatientId = 1, OffListItems = new[] { OffList(1, 1) }, PaymentCurrency = "" },
            new { ExpectedToPay = 0, PatientId = 1, OffListItems = new[] { OffList(1, 1) }, PaymentCurrency = "EUR" }, // bez iznosa u EUR
            new { ExpectedToPay = 0, PatientId = 1, OffListItems = new[] { OffList(1, 1) }, ExpectedPaymentAmount = -1 }
        ];

        foreach (var body in invalid)
            Assert.Equal(HttpStatusCode.BadRequest, (await PostAsync(body)).StatusCode);
    }

    // ---------------------------------------------------------------- Izdavanje po terapiji

    [Fact]
    public async Task Create_TakesFromEarliestBatches_AndSavesOneItemPerBatch()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10), (60, 1), (-1, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0, dosage: "1-0-1");

        var response = await DispenseAsync(therapy, 2);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await AssertStockAsync(medicine, 9, 0, 10);

        var id = (await response.Content.ReadFromJsonAsync<CreatedIdDto>())!.Id;
        var saved = await QueryAsync(db => db.Dispensings.Include(x => x.Items).Include(x => x.Pharmacist).SingleAsync(x => x.Id == id));
        Assert.Equal(therapy.PatientId, saved.PatientId);
        Assert.Equal(therapy.Id, saved.TherapyId);
        Assert.Equal(CustomWebApplicationFactory<Program>.PharmacistEmail, saved.Pharmacist.Email);
        Assert.Equal(DispensingStatus.Completed, saved.Status);
        Assert.Equal(2, saved.Items.Count);
        Assert.All(saved.Items, x =>
        {
            Assert.Equal(1, x.Quantity);
            Assert.Equal(therapy.Items.Single().Id, x.TherapyItemId);
            Assert.False(x.PrescriptionConfirmed);
        });
    }

    [Fact]
    public async Task Create_ReducesWhatPatientCanStillPickUp()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0, dosage: "1-0-1");

        var before = await LookupItemAsync(therapy);
        Assert.Equal((2, 6, 10), (before.BoxesAllowedNow, before.BoxesRemaining, before.AvailableQuantity));

        await DispenseAsync(therapy, 2);

        var after = await LookupItemAsync(therapy);
        Assert.Equal((0, 4, 8), (after.BoxesAllowedNow, after.BoxesRemaining, after.AvailableQuantity));
        Assert.Equal(Today.AddDays(30), after.NextPickupDate);
    }

    [Fact]
    public async Task Create_MoreThanAllowedThisMonth_Returns409()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);

        await AssertConflictAsync(await DispenseAsync(therapy, 2), "za danas je 1");
        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 1)).StatusCode);
        await AssertConflictAsync(await DispenseAsync(therapy, 1), $"od {Today.AddDays(30):dd.MM.yyyy}");
        await AssertStockAsync(medicine, 9);
    }

    [Fact]
    public async Task Create_SkippedMonths_AreLost()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: -60);

        Assert.Equal(1, (await LookupItemAsync(therapy)).BoxesRemaining);
        await AssertConflictAsync(await DispenseAsync(therapy, 2), "za danas je 1");
        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 1)).StatusCode);
    }

    [Fact]
    public async Task Create_PickedUpLastMonth_CanPickUpAgain()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: -30);
        await DispenseAsync(therapy, 1);
        await QueryAsync(async db =>
        {
            var dispensing = await db.Dispensings.SingleAsync(x => x.TherapyId == therapy.Id);
            dispensing.CreatedAtUtc = dispensing.CreatedAtUtc.AddDays(-20);
            return await db.SaveChangesAsync();
        });

        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 1)).StatusCode);
    }

    [Fact]
    public async Task Create_CancelledDispensing_IsNotCounted()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);
        await DispenseAsync(therapy, 1);
        await QueryAsync(async db =>
        {
            (await db.Dispensings.SingleAsync(x => x.TherapyId == therapy.Id)).Status = DispensingStatus.Cancelled;
            return await db.SaveChangesAsync();
        });

        Assert.Equal(1, (await LookupItemAsync(therapy)).BoxesAllowedNow);
    }

    [Fact]
    public async Task Create_UpcomingOrFinishedTherapy_Returns409()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var upcoming = await AddTherapyAsync(medicine, startOffset: 3);
        var finished = await AddTherapyAsync(medicine, startOffset: -90);

        await AssertConflictAsync(await DispenseAsync(upcoming, 1), $"od {Today.AddDays(3):dd.MM.yyyy}");
        await AssertConflictAsync(await DispenseAsync(finished, 1), "završena");
        await AssertStockAsync(medicine, 10);
    }

    [Fact]
    public async Task Create_NotEnoughOfOneMedicine_NothingIsDispensed()
    {
        var available = await AddMedicineAsync(isOnList: true, (300, 10));
        var missing = await AddMedicineAsync(isOnList: false, (300, 1), (-1, 10));
        var therapy = await AddTherapyAsync(available, startOffset: 0);

        var response = await DispenseAsync(therapy, 1, OffList(missing.Id, 2));

        await AssertConflictAsync(response, missing.Name);
        await AssertStockAsync(available, 10);
        await AssertStockAsync(missing, 1, 10);
        Assert.False(await QueryAsync(db => db.Dispensings.AnyAsync(x => x.TherapyId == therapy.Id)));
    }

    [Fact]
    public async Task Create_WrongPatientTherapyOrItem_Returns404()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);
        var other = await AddTherapyAsync(medicine, startOffset: 0);
        var itemId = therapy.Items.Single().Id;

        object[] bodies =
        [
            new { ExpectedToPay = 0, PatientId = int.MaxValue, TherapyId = therapy.Id, TherapyItems = new[] { Item(itemId, 1) } },
            new { ExpectedToPay = 0, other.PatientId, TherapyId = therapy.Id, TherapyItems = new[] { Item(itemId, 1) } },
            new { ExpectedToPay = 0, other.PatientId, TherapyId = other.Id, TherapyItems = new[] { Item(itemId, 1) } }
        ];

        foreach (var body in bodies)
            Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(body)).StatusCode);
    }

    [Fact]
    public async Task Create_DeletedMedicine_Returns409()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);
        await QueryAsync(async db =>
        {
            db.Remove((await db.Medicines.FindAsync(medicine.Id))!);
            return await db.SaveChangesAsync();
        });

        Assert.Equal(0, (await LookupItemAsync(therapy)).AvailableQuantity);
        await AssertConflictAsync(await DispenseAsync(therapy, 1), "Nema dovoljno na lageru");
    }

    // ---------------------------------------------------------------- Van liste

    [Fact]
    public async Task Create_OnlyOffList_WithPrescription()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        var patientId = await AddPatientAsync();

        var response = await PostAsync(new { ExpectedToPay = 0, PatientId = patientId, OffListItems = new[] { OffList(medicine.Id, 3) } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await AssertStockAsync(medicine, 7);
        var item = await QueryAsync(db => db.DispensingItems.Include(x => x.Dispensing).SingleAsync(x => x.MedicineId == medicine.Id));
        Assert.Null(item.Dispensing.TherapyId);
        Assert.Null(item.TherapyItemId);
        Assert.True(item.PrescriptionConfirmed);
    }

    [Fact]
    public async Task Create_OnListMedicineWithoutTherapy_Returns409()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));

        var response = await PostAsync(new { ExpectedToPay = 0, PatientId = await AddPatientAsync(), OffListItems = new[] { OffList(medicine.Id, 1) } });

        await AssertConflictAsync(response, "samo po terapiji");
    }

    [Fact]
    public async Task Create_SameMedicineInTherapyAndOffList_BoxesAreNotCountedTwice()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 2));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);

        await AssertConflictAsync(await DispenseAsync(therapy, 1, OffList(medicine.Id, 2)), "Nema dovoljno");
        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 1, OffList(medicine.Id, 1))).StatusCode);
        await AssertStockAsync(medicine, 0);
    }

    [Fact]
    public async Task StockMedicines_FilterOffList_ReturnsOnlyOffList()
    {
        var onList = await AddMedicineAsync(isOnList: true, (300, 1));
        var offList = await AddMedicineAsync(isOnList: false, (300, 1));
        var client = await PharmacistAsync();

        Assert.Contains(offList.Name, await client.GetStringAsync($"/Stock/medicines?IsOnList=false&Search={offList.Name}"));
        Assert.DoesNotContain(onList.Name, await client.GetStringAsync($"/Stock/medicines?IsOnList=false&Search={onList.Name}"));
    }

    // ---------------------------------------------------------------- Cijena

    [Fact]
    public async Task Create_SavesPrices_ParticipationForOnList_FullPriceForOffList()
    {
        // Lijek s liste se uzima iz dvije serije, pa su to dvije stavke
        var onList = await AddMedicineAsync(isOnList: true, (300, 10), (60, 1));
        var offList = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(onList, 11.40m, 2.85m);
        await SetPriceAsync(offList, 16.10m, null);
        var therapy = await AddTherapyAsync(onList, startOffset: 0, dosage: "1-0-1");

        var response = await DispenseAsync(therapy, 2, expectedToPay: 54.00m, OffList(offList.Id, 3));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var saved = await GetDispensingAsync(therapy);
        Assert.Equal(71.10m, saved.TotalFullPrice);
        Assert.Equal(54.00m, saved.TotalToPay);
        Assert.Equal([2.85m, 2.85m], saved.Items.Where(x => x.MedicineId == onList.Id).Select(x => x.PatientPays));
        Assert.All(saved.Items.Where(x => x.MedicineId == onList.Id), x => Assert.Equal(11.40m, x.UnitPrice));
        var offListItem = saved.Items.Single(x => x.MedicineId == offList.Id);
        Assert.Equal((16.10m, 48.30m), (offListItem.UnitPrice, offListItem.PatientPays));
    }

    [Fact]
    public async Task Create_OffListMedicineInTherapy_PatientPaysFullPrice()
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(medicine, 12.00m, null);
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);

        Assert.Equal(HttpStatusCode.Created, (await DispenseAsync(therapy, 1, expectedToPay: 12.00m)).StatusCode);
        Assert.Equal(12.00m, (await GetDispensingAsync(therapy)).TotalToPay);
    }

    [Fact]
    public async Task Create_PriceChangedLater_OldDispensingKeepsItsPrice()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        await SetPriceAsync(medicine, 4.20m, 1.00m);
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);
        await DispenseAsync(therapy, 1, expectedToPay: 1.00m);

        await SetPriceAsync(medicine, 9.00m, 5.00m);

        var saved = await GetDispensingAsync(therapy);
        Assert.Equal((4.20m, 1.00m), (saved.TotalFullPrice, saved.TotalToPay));
        Assert.Equal((4.20m, 1.00m), (saved.Items.Single().UnitPrice, saved.Items.Single().PatientPays));
    }

    [Fact]
    public async Task Create_PriceChangedSinceShown_Returns409_AndStockIsUntouched()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        await SetPriceAsync(medicine, 4.20m, 1.00m);
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);
        var shown = (await LookupItemAsync(therapy)).PatientPaysPerBox;
        await SetPriceAsync(medicine, 4.20m, 1.50m);

        await AssertConflictAsync(await DispenseAsync(therapy, 1, expectedToPay: shown), "Cijena se u međuvremenu promijenila");

        await AssertStockAsync(medicine, 10);
        Assert.False(await QueryAsync(db => db.Dispensings.AnyAsync(x => x.TherapyId == therapy.Id)));
    }

    [Fact]
    public async Task LookupAndStock_ReturnPricePerBox()
    {
        var onList = await AddMedicineAsync(isOnList: true, (300, 10));
        var offList = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(onList, 4.20m, 1.00m);
        await SetPriceAsync(offList, 16.00m, null);

        var item = await LookupItemAsync(await AddTherapyAsync(onList, startOffset: 0));
        Assert.Equal((true, 4.20m, 1.00m), (item.IsOnList, item.UnitPrice, item.PatientPaysPerBox));

        var page = await (await PharmacistAsync())
            .GetFromJsonAsync<StockPageDto>($"/Stock/medicines?IsOnList=false&Search={offList.Name}");
        var stock = Assert.Single(page!.Items);
        Assert.Equal((false, 16.00m, 16.00m), (stock.IsOnList, stock.UnitPrice, stock.PatientPaysPerBox));
    }

    // ---------------------------------------------------------------- Naplata

    [Fact]
    public async Task Create_WithoutCurrency_PaysInBam_WithRate1()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);

        var response = await PayAsync(patientId, medicine, boxes: 3, expectedToPay: 48.00m);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var payment = await GetPaymentAsync(patientId);
        Assert.Equal(("BAM", 48.00m, 48.00m, 1m), (payment!.Currency.Code, payment.Amount, payment.AmountInBam, payment.ExchangeRate));
    }

    [Fact]
    public async Task Create_InEur_SavesAmountInEur_AndRateToBam()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);

        // 48,00 / 1,95583 = 24,5420... -> 24,54
        var response = await PayAsync(patientId, medicine, boxes: 3, expectedToPay: 48.00m, "eur", 24.54m);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var payment = await GetPaymentAsync(patientId);
        Assert.Equal(("EUR", 24.54m, 48.00m, 1.95583m), (payment!.Currency.Code, payment.Amount, payment.AmountInBam, payment.ExchangeRate));
    }

    [Fact]
    public async Task Create_InEur_HalfCentIsRoundedUp()
    {
        var (patientId, medicine) = await AddOffListAsync(4.25m);

        // 4,25 / 2 = 2,125 -> 2,13. Math.Round bez AwayFromZero bi dao 2,12 (polovina na paran broj).
        await WithEurRateAsync(2m, async () =>
            Assert.Equal(HttpStatusCode.Created, (await PayAsync(patientId, medicine, 1, 4.25m, "EUR", 2.13m)).StatusCode));

        Assert.Equal(2.13m, (await GetPaymentAsync(patientId))!.Amount);
    }

    [Fact]
    public async Task Create_InEur_OnlyTotalIsRounded_NotEachItem()
    {
        var patientId = await AddPatientAsync();
        var first = await AddMedicineAsync(isOnList: false, (300, 10));
        var second = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(first, 0.05m, null);
        await SetPriceAsync(second, 0.05m, null);

        // Po stavci: 0,025 -> 0,03 dva puta = 0,06 EUR. Ukupno: 0,10 / 2 = 0,05 EUR.
        await WithEurRateAsync(2m, async () =>
        {
            var response = await PostAsync(new
            {
                ExpectedToPay = 0.10m,
                PatientId = patientId,
                OffListItems = new[] { OffList(first.Id, 1), OffList(second.Id, 1) },
                PaymentCurrency = "EUR",
                ExpectedPaymentAmount = 0.05m
            });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        });

        Assert.Equal(0.05m, (await GetPaymentAsync(patientId))!.Amount);
    }

    [Fact]
    public async Task Create_RateChangedSinceShown_Returns409_AndStockIsUntouched()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        var shown = await (await PharmacistAsync())
            .GetFromJsonAsync<ConvertedDto>("/Currencies/convert?amount=48&from=BAM&to=EUR");

        await WithEurRateAsync(2m, async () =>
            await AssertConflictAsync(
                await PayAsync(patientId, medicine, 3, 48.00m, "EUR", shown!.ConvertedAmount), "Kurs se u međuvremenu promijenio"));

        await AssertStockAsync(medicine, 10);
        Assert.False(await QueryAsync(db => db.Dispensings.AnyAsync(x => x.PatientId == patientId)));
    }

    [Fact]
    public async Task Create_RateChangedLater_PaymentKeepsItsAmountAndRate()
    {
        var (patientId, medicine) = await AddOffListAsync(16.00m);
        await PayAsync(patientId, medicine, 3, 48.00m, "EUR", 24.54m);

        await WithEurRateAsync(2m, async () =>
        {
            var payment = await GetPaymentAsync(patientId);
            Assert.Equal((24.54m, 1.95583m), (payment!.Amount, payment.ExchangeRate));
        });
    }

    [Fact]
    public async Task Create_NothingToPay_HasNoPayment_EvenInEur()
    {
        var medicine = await AddMedicineAsync(isOnList: true, (300, 10));
        var therapy = await AddTherapyAsync(medicine, startOffset: 0);

        var response = await PostAsync(new
        {
            ExpectedToPay = 0m,
            therapy.PatientId,
            TherapyId = therapy.Id,
            TherapyItems = new[] { Item(therapy.Items.Single().Id, 1) },
            PaymentCurrency = "EUR",
            ExpectedPaymentAmount = 0m
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Null(await GetPaymentAsync(therapy.PatientId));
    }

    // ---------------------------------------------------------------- Pomoćne metode

    private static object Item(int therapyItemId, int quantity) => new { TherapyItemId = therapyItemId, Quantity = quantity };

    private static object OffList(int medicineId, int quantity, bool prescription = true) =>
        new { MedicineId = medicineId, Quantity = quantity, PrescriptionConfirmed = prescription };

    private Task<HttpClient> PharmacistAsync() => factory.GetAuthenticatedClientAsync(
        CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword);

    private async Task<HttpResponseMessage> PostAsync(object body) => await (await PharmacistAsync()).PostAsJsonAsync(Url, body);

    private Task<HttpResponseMessage> DispenseAsync(TherapyEntity therapy, int quantity, params object[] offList) =>
        DispenseAsync(therapy, quantity, expectedToPay: 0m, offList);

    private Task<HttpResponseMessage> DispenseAsync(
        TherapyEntity therapy, int quantity, decimal expectedToPay, params object[] offList) => PostAsync(new
    {
        ExpectedToPay = expectedToPay,
        therapy.PatientId,
        TherapyId = therapy.Id,
        TherapyItems = new[] { Item(therapy.Items.Single().Id, quantity) },
        OffListItems = offList
    });

    private Task<HttpResponseMessage> PayAsync(
        int patientId, MedicineEntity medicine, int boxes, decimal expectedToPay, string? currency = null, decimal? expectedAmount = null) =>
        PostAsync(new
        {
            ExpectedToPay = expectedToPay,
            PatientId = patientId,
            OffListItems = new[] { OffList(medicine.Id, boxes) },
            PaymentCurrency = currency ?? "BAM",
            ExpectedPaymentAmount = expectedAmount
        });

    /// <summary>Novi pacijent i lijek van liste s 10 kutija, po zadanoj cijeni.</summary>
    private async Task<(int PatientId, MedicineEntity Medicine)> AddOffListAsync(decimal price)
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(medicine, price, null);
        return (await AddPatientAsync(), medicine);
    }

    private Task<PaymentEntity?> GetPaymentAsync(int patientId) => QueryAsync(db => db.Payments
        .AsNoTracking()
        .Include(x => x.Currency)
        .SingleOrDefaultAsync(x => x.Dispensing.PatientId == patientId));

    /// <summary>
    /// Novi kurs EUR samo za vrijeme testa. Baza je zajednička svim testovima (koji se izvršavaju jedan po jedan),
    /// pa se kurs na kraju briše, da ostali testovi i dalje imaju 1,95583.
    /// </summary>
    private async Task WithEurRateAsync(decimal rateToBam, Func<Task> action)
    {
        var rateId = await QueryAsync(async db =>
        {
            var rate = new ExchangeRateEntity
            {
                CurrencyId = await db.Currencies.Where(x => x.Code == "EUR").Select(x => x.Id).SingleAsync(),
                RateToBase = rateToBam,
                ValidFromUtc = DateTime.UtcNow.AddSeconds(-1),
                Source = "Test"
            };
            db.ExchangeRates.Add(rate);
            await db.SaveChangesAsync();
            return rate.Id;
        });

        try
        {
            await action();
        }
        finally
        {
            await QueryAsync(async db =>
            {
                db.ExchangeRates.Remove(await db.ExchangeRates.SingleAsync(x => x.Id == rateId));
                return await db.SaveChangesAsync();
            });
        }
    }

    private static async Task AssertConflictAsync(HttpResponseMessage response, string messagePart)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(messagePart, (await response.Content.ReadFromJsonAsync<ErrorMessageDto>())!.Message);
    }

    private async Task<LookupTherapiesQueryItemDto> LookupItemAsync(TherapyEntity therapy)
    {
        var response = await (await PharmacistAsync()).PostAsJsonAsync("/Therapies/lookup", new { Code = therapy.QrCode });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LookupTherapiesQueryDto>())!.Therapies.Single().Items.Single();
    }

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    /// <summary>Količine po serijama, redom kojim su serije dodane.</summary>
    private async Task AssertStockAsync(MedicineEntity medicine, params int[] expected)
    {
        var actual = await QueryAsync(db => db.StockBatches
            .Where(x => x.MedicineId == medicine.Id).OrderBy(x => x.Id).Select(x => x.QuantityAvailable).ToArrayAsync());
        Assert.Equal(expected, actual);
    }

    private Task<MedicineEntity> AddMedicineAsync(bool isOnList, params (int ExpiresInDays, int Available)[] batches) =>
        QueryAsync(async db =>
        {
            var medicine = new MedicineEntity
            {
                Name = $"Izdavanje-{Guid.NewGuid():N}",
                Form = "tableta",
                PackageSize = 30,
                IsOnList = isOnList,
                // Cijena je 0 (iznos za platiti je 0); testovi cijene je postave sa SetPriceAsync
                ParticipationAmount = isOnList ? 0m : null,
                StockBatches = batches.Select((x, i) => new StockBatchEntity
                {
                    BatchNumber = $"S{i}",
                    ExpiryDate = Today.AddDays(x.ExpiresInDays),
                    QuantityReceived = x.Available,
                    QuantityAvailable = x.Available
                }).ToList()
            };
            db.Medicines.Add(medicine);
            await db.SaveChangesAsync();
            return medicine;
        });

    private Task SetPriceAsync(MedicineEntity medicine, decimal price, decimal? participation) => QueryAsync(async db =>
    {
        var saved = await db.Medicines.SingleAsync(x => x.Id == medicine.Id);
        saved.Price = price;
        saved.ParticipationAmount = participation;
        return await db.SaveChangesAsync();
    });

    private Task<DispensingEntity> GetDispensingAsync(TherapyEntity therapy) =>
        QueryAsync(db => db.Dispensings.AsNoTracking().Include(x => x.Items).SingleAsync(x => x.TherapyId == therapy.Id));

    private Task<int> AddPatientAsync() => QueryAsync(async db =>
    {
        var patient = new PatientEntity
        {
            // Izdavanje ne koristi JMBG, a ovako se ne sudara s pacijentima iz drugih testova
            Jmbg = Guid.NewGuid().ToString("N")[..13],
            FirstName = "Izdavanje",
            LastName = "Lijeka",
            DateOfBirth = new DateOnly(1990, 1, 1),
            // Namjerno ne doktor iz seeda, da se ne promijene liste pacijenata u drugim testovima
            DoctorId = await db.Users
                .Where(x => x.Email == CustomWebApplicationFactory<Program>.AdminEmail).Select(x => x.Id).SingleAsync()
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        return patient.Id;
    });

    /// <summary>Terapija od 90 dana za novog pacijenta, s jednim lijekom.</summary>
    private async Task<TherapyEntity> AddTherapyAsync(MedicineEntity medicine, int startOffset, string dosage = "1-0-0")
    {
        var patientId = await AddPatientAsync();
        return await QueryAsync(async db =>
        {
            var therapy = new TherapyEntity
            {
                PatientId = patientId,
                DoctorId = await db.Patients.Where(x => x.Id == patientId).Select(x => x.DoctorId).SingleAsync(),
                DiagnosisCode = "I10",
                Diagnosis = "Hipertenzija",
                StartDate = Today.AddDays(startOffset),
                DurationDays = 90,
                QrCode = Guid.NewGuid(),
                Items = { new TherapyItemEntity { MedicineId = medicine.Id, Dosage = dosage, BoxesNeeded = dosage == "1-0-1" ? 6 : 3 } }
            };
            db.Therapies.Add(therapy);
            await db.SaveChangesAsync();
            return therapy;
        });
    }

    private sealed record CreatedIdDto(int Id);

    private sealed record StockPageDto(List<ListStockMedicinesQueryDto> Items);

    private sealed record ErrorMessageDto(string Message);

    private sealed record ConvertedDto(decimal ConvertedAmount);
}
