using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Therapies.Queries.GetPdf;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Patients;
using Market.Domain.Entities.Settings;
using Market.Domain.Entities.Therapies;

namespace Market.Tests.TherapyTests.IntegrationTests;

/// <summary>Podaci i pristup za PDF terapije; umjesto crtanja se hvataju podaci poslani generatoru.</summary>
public sealed class GetTherapyPdfQueryHandlerTests : IDisposable
{
    private readonly DatabaseContext _db = new(
        new DbContextOptionsBuilder<DatabaseContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options,
        TimeProvider.System);

    private readonly MarketUserEntity _doctor = User("Doktor", "Prvi");
    private readonly MarketUserEntity _patientUser = User("Pacijent", "Prvi");
    private readonly MarketUserEntity _otherUser = User("Neko", "Drugi");
    private readonly MedicineEntity _medicine = new() { Name = "Lijek A", Form = "tableta", PackageSize = 30 };
    private readonly MedicineEntity _insulin = new() { Name = "Inzulin B", Form = "pen", PackageSize = 5, UnitsPerPiece = 300 };
    private readonly TherapyEntity _therapy;
    private readonly CapturingGenerator _generator = new();

    public GetTherapyPdfQueryHandlerTests()
    {
        _therapy = new TherapyEntity
        {
            Doctor = _doctor,
            Patient = new PatientEntity
            {
                FirstName = "Pacijent", LastName = "Prvi", DateOfBirth = new DateOnly(1980, 5, 1),
                Doctor = _doctor, User = _patientUser
            },
            DiagnosisCode = "E11",
            Diagnosis = "Dijabetes",
            StartDate = new DateOnly(2026, 12, 1),
            DurationDays = 30,
            Items =
            [
                new TherapyItemEntity { Medicine = _medicine, Dosage = "1-0-1", BoxesNeeded = 2, Instructions = "Uz obrok" },
                new TherapyItemEntity { Medicine = _insulin, Dosage = "12-0-20", BoxesNeeded = 1 }
            ]
        };
        _db.AddRange(_otherUser, _therapy, new PharmacyEntity { Name = "Apoteka" });
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task DoctorAndPatient_GetTherapyData()
    {
        foreach (var user in new[] { _doctor, _patientUser })
        {
            var therapy = await GetAsync(user);

            Assert.Equal("Pacijent Prvi", therapy.PatientName);
            Assert.Equal("Doktor Prvi", therapy.DoctorName);
            Assert.Equal(new DateOnly(2026, 12, 30), therapy.EndDate);
            Assert.Equal(["Lijek A", "Inzulin B"], therapy.Items.Select(x => x.MedicineName));
            Assert.Equal([false, true], therapy.Items.Select(x => x.IsDosedInUnits));
            Assert.Equal("Apoteka", _generator.Data!.Pharmacy.Name);
        }
    }

    [Fact]
    public async Task OtherUser_ThrowsNotFound() =>
        await Assert.ThrowsAsync<MarketNotFoundException>(() => GetAsync(_otherUser));

    [Fact]
    public async Task DeletedMedicine_StaysInTherapy()
    {
        await DeleteAsync<MedicineEntity>(_medicine.Id);

        Assert.Equal(["Lijek A", "Inzulin B"], (await GetAsync(_doctor)).Items.Select(x => x.MedicineName));
    }

    [Fact]
    public async Task DeletedItem_IsNotInTherapy()
    {
        await DeleteAsync<TherapyItemEntity>(_therapy.Items.First().Id);

        Assert.Equal("Inzulin B", Assert.Single((await GetAsync(_doctor)).Items).MedicineName);
    }

    [Fact]
    public async Task DeletedTherapy_ThrowsNotFound()
    {
        await DeleteAsync<TherapyEntity>(_therapy.Id);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => GetAsync(_doctor));
    }

    [Fact]
    public async Task DeletedPatient_ThrowsNotFound()
    {
        await DeleteAsync<PatientEntity>(_therapy.PatientId);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => GetAsync(_doctor));
    }

    private async Task<TherapyPdfTherapy> GetAsync(MarketUserEntity user)
    {
        var handler = new GetTherapyPdfQueryHandler(_db, new CurrentUser(user.Id), _generator);
        await handler.Handle(new GetTherapyPdfQuery { Id = _therapy.Id }, CancellationToken.None);
        return _generator.Data!.Therapy;
    }

    private async Task DeleteAsync<T>(int id) where T : class
    {
        _db.Remove((await _db.FindAsync<T>(id))!);
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
    }

    private static MarketUserEntity User(string firstname, string lastname) =>
        new() { Firstname = firstname, Lastname = lastname, Email = $"{Guid.NewGuid():N}@test.local", PasswordHash = "x" };

    private sealed class CapturingGenerator : ITherapyPdfGenerator
    {
        public TherapyPdfData? Data { get; private set; }

        public byte[] Generate(TherapyPdfData data)
        {
            Data = data;
            return [];
        }
    }

    private sealed record CurrentUser(int? UserId) : IAppCurrentUser
    {
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsDoctor => false;
        public bool IsPharmacist => false;
        public bool IsPatient => false;
    }
}
