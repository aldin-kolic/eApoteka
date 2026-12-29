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

/// <summary>Zajednički podaci i pozivi za testove izdavanja i storna.</summary>
public abstract class DispensingIntegrationTestBase(CustomWebApplicationFactory<Program> factory)
{
    protected const string Url = "/Dispensings";

    protected static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    protected CustomWebApplicationFactory<Program> Factory { get; } = factory;

    protected static object Item(int therapyItemId, int quantity) => new { TherapyItemId = therapyItemId, Quantity = quantity };

    protected static object OffList(int medicineId, int quantity, bool prescription = true) =>
        new { MedicineId = medicineId, Quantity = quantity, PrescriptionConfirmed = prescription };

    protected Task<HttpClient> PharmacistAsync() => Factory.GetAuthenticatedClientAsync(
        CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword);

    protected async Task<HttpResponseMessage> PostAsync(object body) => await (await PharmacistAsync()).PostAsJsonAsync(Url, body);

    protected Task<HttpResponseMessage> DispenseAsync(TherapyEntity therapy, int quantity, params object[] offList) =>
        DispenseAsync(therapy, quantity, expectedToPay: 0m, offList);

    protected Task<HttpResponseMessage> DispenseAsync(
        TherapyEntity therapy, int quantity, decimal expectedToPay, params object[] offList) => PostAsync(new
    {
        ExpectedToPay = expectedToPay,
        therapy.PatientId,
        TherapyId = therapy.Id,
        TherapyItems = new[] { Item(therapy.Items.Single().Id, quantity) },
        OffListItems = offList
    });

    protected Task<HttpResponseMessage> PayAsync(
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
    protected async Task<(int PatientId, MedicineEntity Medicine)> AddOffListAsync(decimal price)
    {
        var medicine = await AddMedicineAsync(isOnList: false, (300, 10));
        await SetPriceAsync(medicine, price, null);
        return (await AddPatientAsync(), medicine);
    }

    protected Task<PaymentEntity?> GetPaymentAsync(int patientId) => QueryAsync(db => db.Payments
        .AsNoTracking()
        .Include(x => x.Currency)
        .SingleOrDefaultAsync(x => x.Dispensing.PatientId == patientId));

    /// <summary>
    /// Novi kurs EUR samo za vrijeme testa. Baza je zajednička svim testovima (koji se izvršavaju jedan po jedan),
    /// pa se kurs na kraju briše, da ostali testovi i dalje imaju 1,95583.
    /// </summary>
    protected async Task WithEurRateAsync(decimal rateToBam, Func<Task> action)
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

    protected static async Task AssertConflictAsync(HttpResponseMessage response, string messagePart)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(messagePart, (await response.Content.ReadFromJsonAsync<ErrorMessageDto>())!.Message);
    }

    protected async Task<LookupTherapiesQueryItemDto> LookupItemAsync(TherapyEntity therapy)
    {
        var response = await (await PharmacistAsync()).PostAsJsonAsync("/Therapies/lookup", new { Code = therapy.QrCode });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LookupTherapiesQueryDto>())!.Therapies.Single().Items.Single();
    }

    protected async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = Factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    /// <summary>Količine po serijama, redom kojim su serije dodane.</summary>
    protected async Task AssertStockAsync(MedicineEntity medicine, params int[] expected)
    {
        var actual = await QueryAsync(db => db.StockBatches
            .Where(x => x.MedicineId == medicine.Id).OrderBy(x => x.Id).Select(x => x.QuantityAvailable).ToArrayAsync());
        Assert.Equal(expected, actual);
    }

    protected Task<MedicineEntity> AddMedicineAsync(bool isOnList, params (int ExpiresInDays, int Available)[] batches) =>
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

    protected Task SetPriceAsync(MedicineEntity medicine, decimal price, decimal? participation) => QueryAsync(async db =>
    {
        var saved = await db.Medicines.SingleAsync(x => x.Id == medicine.Id);
        saved.Price = price;
        saved.ParticipationAmount = participation;
        return await db.SaveChangesAsync();
    });

    protected Task<DispensingEntity> GetDispensingAsync(TherapyEntity therapy) =>
        QueryAsync(db => db.Dispensings.AsNoTracking().Include(x => x.Items).SingleAsync(x => x.TherapyId == therapy.Id));

    protected Task<int> AddPatientAsync() => QueryAsync(async db =>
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
    protected async Task<TherapyEntity> AddTherapyAsync(MedicineEntity medicine, int startOffset, string dosage = "1-0-0")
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

    protected sealed record CreatedIdDto(int Id);

    protected sealed record ErrorMessageDto(string Message);
}
