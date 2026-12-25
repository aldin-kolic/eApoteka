using Market.Application.Modules.Therapies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Therapies;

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
        await SeedPatientsAsync(context);
        await SeedFindingsAsync(context);
        await SeedStockBatchesAsync(context);
        await SeedTherapyRequestsAsync(context);
        await SeedTherapiesAsync(context);
        await SeedNotificationsAsync(context);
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
    /// Kreira 10 demo pacijenata, podijeljenih na doctor1 i doctor2.
    /// Prva tri su povezana s nalozima patient1..3 (UserId), ostali nemaju nalog.
    /// AnyAsync je ovdje u redu: pacijenti nisu postojali prije ovog issuea, pa ih niko nije mogao unijeti ručno.
    /// </summary>
    private static async Task SeedPatientsAsync(DatabaseContext context)
    {
        if (await context.Patients.AnyAsync())
            return;

        var doctor1 = await context.Users.SingleAsync(u => u.Email == "doctor1@eapoteka.local");
        var doctor2 = await context.Users.SingleAsync(u => u.Email == "doctor2@eapoteka.local");
        var patientUser1 = await context.Users.SingleAsync(u => u.Email == "patient1@eapoteka.local");
        var patientUser2 = await context.Users.SingleAsync(u => u.Email == "patient2@eapoteka.local");
        var patientUser3 = await context.Users.SingleAsync(u => u.Email == "patient3@eapoteka.local");

        // Regije u JMBG-u (BiH): 11 Bihać, 15 Mostar, 17 Sarajevo, 18 Tuzla, 19 Zenica.
        // Broj (BBB): 000-499 muško, 500-999 žensko.
        var patients = new List<PatientEntity>
        {
            CreatePatient("Selma", "Kovačević", new DateOnly(1988, 4, 12), 18, 512, "061 234 567", "Titova 3", "Tuzla", doctor1.Id, patientUser1.Id),
            CreatePatient("Haris", "Delić", new DateOnly(1975, 9, 3), 18, 105, "062 345 678", "Trg slobode 4", "Tuzla", doctor1.Id, patientUser2.Id),
            CreatePatient("Merima", "Husić", new DateOnly(1992, 11, 21), 15, 537, "063 456 789", "Mostarska 7", "Konjic", doctor2.Id, patientUser3.Id),
            CreatePatient("Kemal", "Mujić", new DateOnly(1956, 1, 7), 17, 23, "061 111 222", "Zelenih beretki 15", "Sarajevo", doctor1.Id),
            CreatePatient("Amela", "Zukić", new DateOnly(1963, 6, 30), 17, 645, "062 222 333", "Hamdije Kreševljakovića 20", "Sarajevo", doctor1.Id),
            CreatePatient("Nedim", "Hadžić", new DateOnly(1981, 2, 14), 19, 211, "061 333 444", "Masarykova 9", "Zenica", doctor2.Id),
            CreatePatient("Jasmina", "Omerović", new DateOnly(1970, 10, 25), 17, 780, null, "Grbavička 41", "Sarajevo", doctor2.Id),
            CreatePatient("Adnan", "Karić", new DateOnly(2001, 5, 9), 17, 318, "060 444 555", "Džemala Bijedića 120", "Sarajevo", doctor1.Id),
            CreatePatient("Lejla", "Begić", new DateOnly(2015, 12, 18), 17, 902, "061 555 666", "Ložionička 3", "Sarajevo", doctor2.Id),
            CreatePatient("Senad", "Ibrić", new DateOnly(1949, 8, 2), 11, 57, null, "Bosanska 12", "Bihać", doctor2.Id)
        };

        context.Patients.AddRange(patients);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {patients.Count} patients added.");
    }

    /// <summary>
    /// Kreira nalaze specijalista koji se uklapaju u seed lijekove (hipertenzija, dijabetes, astma, infekcije),
    /// da doktor u #11/#12 ima na osnovu čega propisati terapiju. Jasmina Omerović namjerno nema nalaz.
    /// Datumi su relativni u odnosu na danas.
    /// </summary>
    private static async Task SeedFindingsAsync(DatabaseContext context)
    {
        if (await context.SpecialistFindings.AnyAsync())
            return;

        var patients = await context.Patients
            .ToDictionaryAsync(p => $"{p.FirstName} {p.LastName}");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var findings = new List<SpecialistFindingEntity>
        {
            // Selma Kovačević - dijabetes, kasnije i povišen pritisak
            CreateFinding(patients["Selma Kovačević"], "dr. Mirza Halilović", "Endokrinologija", today.AddDays(-120),
                "E11.9", "Dijabetes melitus tip 2 bez komplikacija",
                "HbA1c 7,8%, glikemija natašte 8,4 mmol/L. Preporuka: metformin 2 x 500 mg, dijeta i fizička aktivnost. Kontrola HbA1c za 3 mjeseca."),
            CreateFinding(patients["Selma Kovačević"], "dr. Edin Mehić", "Kardiologija", today.AddDays(-40),
                "I10", "Esencijalna (primarna) hipertenzija",
                "TA 150/95 mmHg u više mjerenja, EKG uredan. Preporuka: ramipril 2,5 mg ujutro, smanjen unos soli, kontrola za 6 sedmica."),

            // Haris Delić - hipertenzija i povišen holesterol
            CreateFinding(patients["Haris Delić"], "dr. Edin Mehić", "Kardiologija", today.AddDays(-200),
                "I10", "Esencijalna (primarna) hipertenzija",
                "TA 160/100 mmHg, hipertrofija lijeve komore na UZ srca. Preporuka: amlodipin 5 mg + enalapril 5 mg dnevno."),
            CreateFinding(patients["Haris Delić"], "dr. Edin Mehić", "Kardiologija", today.AddDays(-60),
                "E78.5", "Hiperlipidemija, nespecificirana",
                "Ukupni holesterol 7,2 mmol/L, LDL 4,9 mmol/L. Preporuka: statin (atorvastatin 20 mg uveče), kontrola lipida za 3 mjeseca."),

            // Merima Husić - astma
            CreateFinding(patients["Merima Husić"], "dr. Aida Ćosić", "Pulmologija", today.AddDays(-90),
                "J45.0", "Pretežno alergijska astma",
                "Spirometrija: reverzibilna opstrukcija, FEV1 72%. Preporuka: salmeterol/flutikazon 25/125 mcg 2 x 2 udaha, salbutamol po potrebi."),

            // Kemal Mujić - srčana slabost, fibrilacija atrija, dijabetes
            CreateFinding(patients["Kemal Mujić"], "dr. Mirza Halilović", "Endokrinologija", today.AddDays(-300),
                "E11.9", "Dijabetes melitus tip 2 bez komplikacija",
                "Dugogodišnji dijabetes, HbA1c 8,1%. Preporuka: metformin 2 x 1000 mg + gliklazid, uvođenje inzulina ako HbA1c ostane > 8%."),
            CreateFinding(patients["Kemal Mujić"], "dr. Edin Mehić", "Kardiologija", today.AddDays(-150),
                "I50.0", "Kongestivna srčana insuficijencija",
                "EF 38%, otoci potkoljenica, NYHA II. Preporuka: bisoprolol 5 mg, ramipril 2,5 mg, furosemid 40 mg ujutro, spironolakton 25 mg."),
            CreateFinding(patients["Kemal Mujić"], "dr. Selma Hasić", "Kardiologija", today.AddDays(-30),
                "I48", "Fibrilacija i undulacija atrija",
                "Holter EKG: perzistentna fibrilacija atrija, frekvencija komora 95/min. Preporuka: oralna antikoagulantna terapija (acenokumarol) uz kontrolu INR-a."),

            // Amela Zukić - hipertenzija
            CreateFinding(patients["Amela Zukić"], "dr. Selma Hasić", "Kardiologija", today.AddDays(-75),
                "I10", "Esencijalna (primarna) hipertenzija",
                "TA 155/90 mmHg. Preporuka: lizinopril/hidrohlortiazid 10/12,5 mg ujutro, samokontrola pritiska kod kuće."),

            // Nedim Hadžić - akutni sinusitis
            CreateFinding(patients["Nedim Hadžić"], "dr. Damir Pašić", "Otorinolaringologija", today.AddDays(-10),
                "J01.0", "Akutni maksilarni sinusitis",
                "Bol i pritisak u predjelu maksilarnih sinusa 10 dana, gnojni sekret. Preporuka: amoksicilin/klavulanska kiselina 500/125 mg 3 x dnevno 7 dana."),

            // Adnan Karić - upala krajnika
            CreateFinding(patients["Adnan Karić"], "dr. Damir Pašić", "Otorinolaringologija", today.AddDays(-5),
                "J03.9", "Akutni tonzilitis, nespecificiran",
                "Temperatura 38,7 °C, gnojne naslage na tonzilama, brzi test na streptokok pozitivan. Preporuka: amoksicilin 500 mg 3 x dnevno 10 dana."),

            // Lejla Begić (dijete) - astma
            CreateFinding(patients["Lejla Begić"], "dr. Amila Kadić", "Pedijatrijska pulmologija", today.AddDays(-180),
                "J45.0", "Pretežno alergijska astma",
                "Noćni kašalj i zviždanje pri naporu, pozitivan kožni test na grinje. Preporuka: montelukast 4 mg uveče, salbutamol po potrebi."),

            // Senad Ibrić - KOPB i hipertenzija
            CreateFinding(patients["Senad Ibrić"], "dr. Edin Mehić", "Kardiologija", today.AddDays(-400),
                "I10", "Esencijalna (primarna) hipertenzija",
                "TA 165/95 mmHg, uredna bubrežna funkcija. Preporuka: perindopril 4 mg + indapamid 1,5 mg ujutro."),
            CreateFinding(patients["Senad Ibrić"], "dr. Aida Ćosić", "Pulmologija", today.AddDays(-100),
                "J44.9", "Hronična opstruktivna plućna bolest, nespecificirana",
                "Dugogodišnji pušač, FEV1/FVC 0,62, dispneja pri umjerenom naporu. Preporuka: tiotropij 18 mcg jednom dnevno, prestanak pušenja.")
        };

        context.SpecialistFindings.AddRange(findings);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {findings.Count} specialist findings added.");
    }

    /// <summary>
    /// Kreira serije na lageru. Datumi isteka su relativni u odnosu na danas, da serije ne "isteknu" same od sebe.
    /// Većina lijekova dobije 1-3 obične serije (dovoljno iznad MinStockLevel), a nekoliko lijekova
    /// ima namjerno "zanimljive" slučajeve za kasnije flowove:
    ///   Concor 5 mg       - dvije serije različitog roka (FEFO, #18)
    ///   Amoxibos 500 mg   - serija koja ističe za manje od 30 dana (provjera rokova, #22)
    ///   Duoclav 500/125   - serija kojoj je rok već istekao (ne smije se izdati)
    ///   Lantus 100 j./ml  - ukupna količina ispod MinStockLevel (obavijest farmaceutu, #23)
    ///   Spiriva, Tresiba  - bez ijedne serije ("nema na stanju")
    /// </summary>
    private static async Task SeedStockBatchesAsync(DatabaseContext context)
    {
        if (await context.StockBatches.AnyAsync())
            return;

        var medicines = await context.Medicines
            .OrderBy(m => m.Id)
            .ToListAsync();

        var byName = medicines.ToDictionary(m => m.Name);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var batches = new List<StockBatchEntity>();

        // --- Posebni slučajevi ---
        // FEFO: izdaje se prvo serija koja prije ističe (MK26-1201), bez obzira kojim redom su stigle.
        batches.Add(CreateBatch(byName["Concor 5 mg"], "MK26-1201", today.AddMonths(4), 40, 12));
        batches.Add(CreateBatch(byName["Concor 5 mg"], "MK26-1544", today.AddMonths(14), 30, 30));

        // Ističe za 20 dana + jedna svježa serija.
        batches.Add(CreateBatch(byName["Amoxibos 500 mg"], "BO25-0877", today.AddDays(20), 50, 8));
        batches.Add(CreateBatch(byName["Amoxibos 500 mg"], "BO26-0412", today.AddMonths(18), 40, 40));

        // Rok istekao prije 10 dana + jedna važeća serija.
        batches.Add(CreateBatch(byName["Duoclav 500 mg/125 mg"], "BO24-0193", today.AddDays(-10), 30, 5));
        batches.Add(CreateBatch(byName["Duoclav 500 mg/125 mg"], "BO26-0655", today.AddMonths(11), 30, 26));

        // Ispod minimuma: MinStockLevel 10, na stanju samo 3.
        batches.Add(CreateBatch(byName["Lantus 100 j./ml"], "SA26-3310", today.AddMonths(9), 20, 3));

        var specialCases = new HashSet<string>
        {
            "Concor 5 mg", "Amoxibos 500 mg", "Duoclav 500 mg/125 mg", "Lantus 100 j./ml",
            "Spiriva 18 mcg", "Tresiba 100 i.j./ml" // ova dva namjerno nemaju nijednu seriju
        };

        // --- Obične serije za ostale lijekove ---
        // Bez Random-a: vrijednosti zavise od rednog broja lijeka, pa je seed isti pri svakom pokretanju.
        var i = 0;
        foreach (var medicine in medicines.Where(m => !specialCases.Contains(m.Name)))
        {
            var batchCount = 1 + i % 3;

            for (var b = 0; b < batchCount; b++)
            {
                var expiry = today.AddMonths(6 + (i * 5 + b * 7) % 19); // 6-24 mjeseca od danas
                var received = medicine.MinStockLevel + 20 + 10 * b;
                var available = received - (i + b) % 4 * 5;             // dio je već izdat

                var batchNumber = $"{ManufacturerPrefix(medicine.Manufacturer)}{expiry.Year % 100 - 2:00}-{1000 + (i * 37 + b * 211) % 9000:0000}";

                batches.Add(CreateBatch(medicine, batchNumber, expiry, received, available));
            }

            i++;
        }

        context.StockBatches.AddRange(batches);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {batches.Count} stock batches added.");
    }

    /// <summary>
    /// Kreira demo zahtjeve za terapiju za pacijente koji imaju korisnički nalog (patient1-3).
    /// Selma (patient1) ima sva tri statusa, pa se s jednom prijavom vidi cijela lista.
    /// Redoslijed je od najstarijeg ka najnovijem. Ako pacijent ili lijek više ne postoji, zahtjev se preskače.
    /// </summary>
    private static async Task SeedTherapyRequestsAsync(DatabaseContext context)
    {
        if (await context.TherapyRequests.AnyAsync())
            return;

        var requests = new List<TherapyRequestEntity>();

        await AddAsync("patient1@eapoteka.local", "Glucophage 500 mg", TherapyRequestStatus.Approved,
            "Ostalo mi je tableta za još sedam dana, molim Vas da mi produžite terapiju.");
        await AddAsync("patient1@eapoteka.local", "Januvia 100 mg", TherapyRequestStatus.Rejected,
            "Ovaj lijek sam ranije koristila uz metformin, molim Vas da mi ga ponovo propišete.",
            "Potreban je novi nalaz HbA1c, zadnji je stariji od tri mjeseca. Uradite nalaz pa pošaljite novi zahtjev.");
        await AddAsync("patient2@eapoteka.local", "Amlopin 5 mg", TherapyRequestStatus.Approved,
            "Redovna terapija za pritisak, potrebna mi je nova kutija.");
        await AddAsync("patient3@eapoteka.local", "Ventolin inhaler 100 mcg/doza", TherapyRequestStatus.Rejected,
            "Potrošila sam inhaler, molim Vas za novi.",
            "Inhaler se troši prebrzo, što znači da astma nije pod kontrolom. Javite se na pregled.");
        await AddAsync("patient2@eapoteka.local", "Atoris 20 mg", TherapyRequestStatus.Pending,
            "Pri kraju sam s tabletama za holesterol, molim Vas za novi recept.");
        await AddAsync("patient1@eapoteka.local", "Prilinda 2,5 mg", TherapyRequestStatus.Pending,
            "Pritisak je sada uredan, molim Vas da nastavim s istom terapijom.");

        if (requests.Count == 0)
            return;

        context.TherapyRequests.AddRange(requests);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {requests.Count} therapy requests added.");

        async Task AddAsync(string patientEmail, string medicineName, TherapyRequestStatus status, string note, string? doctorComment = null)
        {
            var patient = await context.Patients.FirstOrDefaultAsync(p => p.User != null && p.User.Email == patientEmail);
            var medicine = await context.Medicines.FirstOrDefaultAsync(m => m.Name == medicineName);

            if (patient is null || medicine is null)
                return;

            requests.Add(new TherapyRequestEntity
            {
                PatientId = patient.Id,
                DoctorId = patient.DoctorId,
                MedicineId = medicine.Id,
                Note = note,
                Status = status,
                DoctorComment = doctorComment,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Kreira jednu demo terapiju: Selma (patient1), iz njenog prihvaćenog zahtjeva za Glucophage.
    /// Harisov prihvaćen zahtjev namjerno ostaje bez terapije, za demonstraciju propisivanja.
    /// Ako zahtjev ili nalaz više ne postoji, terapija se preskače.
    /// </summary>
    private static async Task SeedTherapiesAsync(DatabaseContext context)
    {
        if (await context.Therapies.AnyAsync())
            return;

        var request = await context.TherapyRequests.Include(r => r.Medicine).FirstOrDefaultAsync(r =>
            r.Patient.User != null && r.Patient.User.Email == "patient1@eapoteka.local"
            && r.Medicine.Name == "Glucophage 500 mg"
            && r.Status == TherapyRequestStatus.Approved);

        if (request is null)
            return;

        var finding = await context.SpecialistFindings.FirstOrDefaultAsync(f =>
            f.PatientId == request.PatientId && f.DiagnosisCode == "E11.9");

        if (finding is null)
            return;

        context.Therapies.Add(new TherapyEntity
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            TherapyRequestId = request.Id,
            SpecialistFindingId = finding.Id,
            DiagnosisCode = finding.DiagnosisCode,
            Diagnosis = finding.Diagnosis,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DurationDays = TherapyEntity.Constraints.MaxDurationDays,
            QrCode = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow,
            Items =
            {
                new TherapyItemEntity
                {
                    MedicineId = request.MedicineId,
                    Dosage = "1-0-1",
                    BoxesNeeded = BoxCalculator.Calculate("1-0-1", TherapyEntity.Constraints.MaxDurationDays, request.Medicine.PackageSize),
                    Instructions = "Uz obrok",
                    CreatedAtUtc = DateTime.UtcNow
                }
            }
        });
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: 1 therapy added.");
    }

    /// <summary>
    /// Kreira demo obavijesti za Selmu (patient1) iz njenih obrađenih zahtjeva i terapija.
    /// Prihvaćeni zahtjevi su već pročitani, a odbijeni i terapije nisu, pa se vide oba stanja.
    /// </summary>
    private static async Task SeedNotificationsAsync(DatabaseContext context)
    {
        if (await context.Notifications.AnyAsync())
            return;

        var patient = await context.Patients.FirstOrDefaultAsync(p =>
            p.User != null && p.User.Email == "patient1@eapoteka.local");

        if (patient?.UserId is null)
            return;

        var requests = await context.TherapyRequests
            .Include(r => r.Medicine)
            .Where(r => r.PatientId == patient.Id && r.Status != TherapyRequestStatus.Pending)
            .OrderBy(r => r.Id)
            .ToListAsync();

        var therapies = await context.Therapies
            .Where(t => t.PatientId == patient.Id)
            .OrderBy(t => t.Id)
            .ToListAsync();

        var notifications = new List<NotificationEntity>();

        foreach (var request in requests)
        {
            var approved = request.Status == TherapyRequestStatus.Approved;
            Add(approved ? NotificationType.TherapyRequestApproved : NotificationType.TherapyRequestRejected,
                request.Medicine.Name, isRead: approved);
        }

        foreach (var therapy in therapies)
            Add(NotificationType.TherapyPrescribed, therapy.Diagnosis, isRead: false);

        if (notifications.Count == 0)
            return;

        // Jedna po jedna: CreatedAtUtc se upisuje pri snimanju, a lista se sortira po njemu
        foreach (var notification in notifications)
        {
            context.Notifications.Add(notification);
            await context.SaveChangesAsync();
        }

        Console.WriteLine($"✅ Dynamic seed: {notifications.Count} notifications added.");

        void Add(NotificationType type, string subject, bool isRead) => notifications.Add(new NotificationEntity
        {
            UserId = patient.UserId.Value,
            Type = type,
            Subject = subject,
            IsRead = isRead,
            CreatedAtUtc = DateTime.UtcNow
        });
    }

    private static StockBatchEntity CreateBatch(
        MedicineEntity medicine, string batchNumber, DateOnly expiryDate, int quantityReceived, int quantityAvailable) => new()
    {
        MedicineId = medicine.Id,
        BatchNumber = batchNumber,
        ExpiryDate = expiryDate,
        QuantityReceived = quantityReceived,
        QuantityAvailable = quantityAvailable,
        CreatedAtUtc = DateTime.UtcNow
    };

    /// <summary>Prva dva slova proizvođača, npr. "Bosnalijek d.d." -> "BO", "Krka d.d." -> "KR".</summary>
    private static string ManufacturerPrefix(string manufacturer) =>
        new string(manufacturer.Where(char.IsLetter).Take(2).ToArray()).ToUpperInvariant();

    private static SpecialistFindingEntity CreateFinding(
        PatientEntity patient, string specialistName, string specialty, DateOnly findingDate,
        string diagnosisCode, string diagnosis, string description) => new()
    {
        PatientId = patient.Id,
        SpecialistName = specialistName,
        Specialty = specialty,
        FindingDate = findingDate,
        DiagnosisCode = diagnosisCode,
        Diagnosis = diagnosis,
        Description = description,
        CreatedAtUtc = DateTime.UtcNow
    };

    private static PatientEntity CreatePatient(
        string firstName, string lastName, DateOnly dateOfBirth, int region, int number,
        string? phone, string? address, string? city, int doctorId, int? userId = null) => new()
    {
        Jmbg = BuildJmbg(dateOfBirth, region, number),
        FirstName = firstName,
        LastName = lastName,
        DateOfBirth = dateOfBirth,
        Phone = phone,
        Address = address,
        City = city,
        DoctorId = doctorId,
        UserId = userId,
        CreatedAtUtc = DateTime.UtcNow
    };

    /// <summary>
    /// Sastavlja JMBG (DDMMGGG RR BBB K) iz datuma rođenja, regije i broja i računa kontrolnu cifru.
    /// Ako kontrolna cifra ispadne 10, taj broj ne daje ispravan JMBG: baca izuzetak da se odabere drugi.
    /// </summary>
    private static string BuildJmbg(DateOnly dateOfBirth, int region, int number)
    {
        var first12 = $"{dateOfBirth:ddMM}{dateOfBirth.Year % 1000:000}{region:00}{number:000}";
        var d = first12.Select(c => c - '0').ToArray();

        var sum = 7 * (d[0] + d[6]) + 6 * (d[1] + d[7]) + 5 * (d[2] + d[8])
                + 4 * (d[3] + d[9]) + 3 * (d[4] + d[10]) + 2 * (d[5] + d[11]);

        var k = 11 - (sum % 11);

        if (k == 10)
            throw new InvalidOperationException($"JMBG {first12}? nema ispravnu kontrolnu cifru - promijeni broj (BBB).");

        var controlDigit = k == 11 ? 0 : k;
        var jmbg = first12 + controlDigit;

        // Seeder JMBG sastavlja, a Jmbg.IsValid ga provjerava: ako se pravila razidju, seed odmah pada.
        if (!Jmbg.IsValid(jmbg))
            throw new InvalidOperationException($"Seed JMBG {jmbg} nije ispravan po pravilima iz Jmbg.IsValid.");

        return jmbg;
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