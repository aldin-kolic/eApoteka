using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{

    public static async Task SeedAsync(DatabaseContext context)
    {
        // Šema baze se ne kreira ovdje: DatabaseInitializer prije seed-a pokreće migracije
        // (SQL Server) ili EnsureCreated (InMemory baza u testovima).

        await SeedUsersAsync(context);
        await SeedMedicinesAsync(context);
        await SeedExchangeRatesAsync(context);
    }



    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// Uloge i IsEnabled se postavljaju eksplicitno (baza nema default vrijednosti za njih).
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var admin = new MarketUserEntity
        {
            Firstname = "Admin",
            Lastname = "Market",
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            Address = "Maršala Tita 1",
            City = "Sarajevo",
            IsAdmin = true,
            IsDoctor = false,
            IsPharmacist = false,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var doctor1 = new MarketUserEntity
        {
            Firstname = "Amra",
            Lastname = "Hodžić",
            Email = "doctor1@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Doctor123!"),
            Address = "Ferhadija 12",
            City = "Sarajevo",
            IsAdmin = false,
            IsDoctor = true,
            IsPharmacist = false,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var doctor2 = new MarketUserEntity
        {
            Firstname = "Emir",
            Lastname = "Begović",
            Email = "doctor2@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Doctor123!"),
            Address = "Kneza Domagoja 22",
            City = "Mostar",
            IsAdmin = false,
            IsDoctor = true,
            IsPharmacist = false,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var pharmacist1 = new MarketUserEntity
        {
            Firstname = "Lejla",
            Lastname = "Mehmedović",
            Email = "pharmacist1@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Pharmacist123!"),
            Address = "Kralja Tvrtka 5",
            City = "Zenica",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = true,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var pharmacist2 = new MarketUserEntity
        {
            Firstname = "Tarik",
            Lastname = "Softić",
            Email = "pharmacist2@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Pharmacist123!"),
            Address = "Bulevar Meše Selimovića 15",
            City = "Sarajevo",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = true,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var patient1 = new MarketUserEntity
        {
            Firstname = "Selma",
            Lastname = "Kovačević",
            Email = "patient1@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Patient123!"),
            Address = "Titova 3",
            City = "Tuzla",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = false,
            IsPatient = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var patient2 = new MarketUserEntity
        {
            Firstname = "Haris",
            Lastname = "Delić",
            Email = "patient2@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Patient123!"),
            Address = "Trg slobode 4",
            City = "Tuzla",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = false,
            IsPatient = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var patient3 = new MarketUserEntity
        {
            Firstname = "Merima",
            Lastname = "Husić",
            Email = "patient3@eapoteka.local",
            PasswordHash = hasher.HashPassword(null!, "Patient123!"),
            Address = "Mostarska 7",
            City = "Konjic",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = false,
            IsPatient = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Firstname = "Swagger",
            Lastname = "Demo",
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            Address = "Zmaja od Bosne 8",
            City = "Sarajevo",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = true,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForTests = new MarketUserEntity
        {
            Firstname = "Test",
            Lastname = "User",
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            Address = "Titova 3",
            City = "Tuzla",
            IsAdmin = false,
            IsDoctor = false,
            IsPharmacist = true,
            IsPatient = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        context.Users.AddRange(
            admin,
            doctor1,
            doctor2,
            pharmacist1,
            pharmacist2,
            patient1,
            patient2,
            patient3,
            dummyForSwagger,
            dummyForTests
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    /// <summary>
    /// Dodaje lijekove iz MedicineSeedData koji još ne postoje u bazi (poređenje po nazivu).
    /// Ne koristi AnyAsync: lijekovi uneseni ručno kroz admin CRUD ne smiju zaustaviti seed.
    /// </summary>
    private static async Task SeedMedicinesAsync(DatabaseContext context)
    {
        var existingNames = await context.Medicines
            .Select(m => m.Name)
            .ToListAsync();

        var toAdd = MedicineSeedData.GetAll()
            .Where(m => !existingNames.Contains(m.Name))
            .ToList();

        if (toAdd.Count == 0)
            return;

        foreach (var medicine in toAdd)
            medicine.CreatedAtUtc = DateTime.UtcNow;

        context.Medicines.AddRange(toAdd);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {toAdd.Count} medicines added.");
    }

    /// <summary>
    /// Približni kursevi za USD, CHF, GBP i RSD na četiri datuma u 2026, da konverzija radi odmah nakon pokretanja.
    /// Valute i fiksni kurs EUR (1,95583) dolaze iz migracije (StaticDataSeeder).
    /// Nisu stvarni kursevi: u produkciji ih unosi administrator ili se preuzimaju preko ExchangeRates:Provider.
    /// </summary>
    private static async Task SeedExchangeRatesAsync(DatabaseContext context)
    {
        const string source = "Seed (približno)";

        if (await context.ExchangeRates.AnyAsync(r => r.Source == source))
            return;

        // KM za 1 jedinicu valute, redom za 01.01, 01.04, 01.07. i 01.10.2026.
        var approximateRates = new Dictionary<string, decimal[]>
        {
            ["USD"] = [1.6650m, 1.6800m, 1.6600m, 1.6750m],
            ["CHF"] = [2.0900m, 2.1000m, 2.0850m, 2.0950m],
            ["GBP"] = [2.2400m, 2.2550m, 2.2300m, 2.2450m],
            ["RSD"] = [0.016690m, 0.016685m, 0.016692m, 0.016688m]
        };

        DateTime[] validFromDates =
        [
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc)
        ];

        var codes = approximateRates.Keys.ToList();
        var currencyIdsByCode = await context.Currencies
            .Where(c => codes.Contains(c.Code))
            .ToDictionaryAsync(c => c.Code, c => c.Id);

        var rates = new List<ExchangeRateEntity>();
        foreach (var (code, values) in approximateRates)
        {
            if (!currencyIdsByCode.TryGetValue(code, out var currencyId))
                continue;

            for (var i = 0; i < validFromDates.Length; i++)
            {
                rates.Add(new ExchangeRateEntity
                {
                    CurrencyId = currencyId,
                    RateToBase = values[i],
                    ValidFromUtc = validFromDates[i],
                    Source = source,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        context.ExchangeRates.AddRange(rates);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {rates.Count} approximate exchange rates added.");
    }
}