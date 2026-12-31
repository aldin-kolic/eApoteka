using Market.Application.Modules.Stock.Commands.RunDailyCheck;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Notifications;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.StockTests.UnitTests;

public sealed class RunDailyStockCheckUnitTests : IDisposable
{
    private const int MinStock = 10;
    private const int WarningDays = 30;

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 19, 7, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly MarketUserEntity _pharmacist;

    private DateOnly Today => DateOnly.FromDateTime(_clock.GetLocalNow().Date);
    private DateOnly FarExpiry => Today.AddDays(WarningDays + 365);

    public RunDailyStockCheckUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _ctx = new DatabaseContext(options, _clock);
        _ctx.Database.EnsureCreated();
        _ctx.AppSettings.Single().ExpiryWarningDays = WarningDays;
        _pharmacist = AddUser("farmaceut", isPharmacist: true);
    }

    public void Dispose() => _ctx.Dispose();

    [Theory]
    [InlineData(MinStock - 1, 1)]
    [InlineData(MinStock, 0)]
    [InlineData(MinStock + 1, 0)]
    public async Task LowStock_IsReportedOnlyBelowMinimum(int quantity, int expected)
    {
        var medicine = AddMedicine();
        AddBatch(medicine, quantity, FarExpiry);

        Assert.Equal(expected, await RunAsync());
        Assert.Equal(expected, await _ctx.Notifications.CountAsync());
    }

    [Fact]
    public async Task LowStock_SumsAllValidBatches()
    {
        var medicine = AddMedicine();
        AddBatch(medicine, MinStock - 1, FarExpiry);
        AddBatch(medicine, 1, FarExpiry);

        Assert.Equal(0, await RunAsync());
    }

    [Fact]
    public async Task LowStock_IgnoresExpiredBatch()
    {
        var medicine = AddMedicine();
        AddBatch(medicine, MinStock * 10, Today.AddDays(-1));

        Assert.Equal(1, await RunAsync());

        // Samo manjak; za isteklu seriju nema obavijesti
        var notification = await _ctx.Notifications.SingleAsync();
        Assert.Equal(NotificationType.LowStock, notification.Type);
    }

    [Fact]
    public async Task LowStock_ReportsMedicineWithoutBatches()
    {
        var medicine = AddMedicine();

        Assert.Equal(1, await RunAsync());

        var notification = await _ctx.Notifications.SingleAsync();
        Assert.Equal(NotificationType.LowStock, notification.Type);
        Assert.Equal(_pharmacist.Id, notification.UserId);
        Assert.Equal(medicine.Id, notification.MedicineId);
        Assert.Null(notification.StockBatchId);
        Assert.Equal(medicine.Name, notification.Subject);
        Assert.False(notification.IsRead);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(WarningDays, 1)]
    [InlineData(WarningDays + 1, 0)]
    public async Task BatchExpiring_IsReportedFromTodayUntilWarningLimit(int daysUntilExpiry, int expected)
    {
        var medicine = AddMedicine();
        AddBatch(medicine, MinStock, FarExpiry);
        var batch = AddBatch(medicine, 1, Today.AddDays(daysUntilExpiry));

        Assert.Equal(expected, await RunAsync());

        var notifications = await _ctx.Notifications.ToListAsync();
        Assert.Equal(expected, notifications.Count);
        Assert.All(notifications, x =>
        {
            Assert.Equal(NotificationType.BatchExpiring, x.Type);
            Assert.Equal(batch.Id, x.StockBatchId);
            Assert.Equal(medicine.Id, x.MedicineId);
        });
    }

    [Fact]
    public async Task BatchExpiring_IgnoresEmptyBatch()
    {
        var medicine = AddMedicine();
        AddBatch(medicine, MinStock, FarExpiry);
        AddBatch(medicine, 0, Today.AddDays(1));

        Assert.Equal(0, await RunAsync());
    }

    [Fact]
    public async Task DeletedMedicine_IsNotReported()
    {
        var medicine = AddMedicine();
        AddBatch(medicine, 1, Today.AddDays(1));
        medicine.IsDeleted = true;

        Assert.Equal(0, await RunAsync());
    }

    [Fact]
    public async Task SecondRun_DoesNotCreateDuplicates_EvenWhenRead()
    {
        var medicine = AddMedicine();
        AddBatch(medicine, 1, Today.AddDays(5));

        Assert.Equal(2, await RunAsync());

        await _ctx.Notifications.ForEachAsync(x => x.IsRead = true);
        _clock.Advance(TimeSpan.FromDays(1));

        Assert.Equal(0, await RunAsync());
        Assert.Equal(2, await _ctx.Notifications.CountAsync());
    }

    [Fact]
    public async Task LowStock_IsReportedAgainAfterNewBatch_AndOnlyOnce()
    {
        var medicine = AddMedicine();
        Assert.Equal(1, await RunAsync());

        // Stigla je nova serija: lijek je iznad minimuma
        _clock.Advance(TimeSpan.FromDays(1));
        var batch = AddBatch(medicine, MinStock, FarExpiry);
        Assert.Equal(0, await RunAsync());

        // Potrošena je, pa je lijek opet ispod minimuma
        _clock.Advance(TimeSpan.FromDays(1));
        batch.QuantityAvailable = 1;
        Assert.Equal(1, await RunAsync());

        _clock.Advance(TimeSpan.FromDays(1));
        Assert.Equal(0, await RunAsync());
    }

    [Fact]
    public async Task OnlyEnabledPharmacistsAreNotified()
    {
        AddUser("iskljucen", isPharmacist: true, isEnabled: false);
        AddUser("pacijent", isPharmacist: false);
        var second = AddUser("farmaceut2", isPharmacist: true);
        AddMedicine();

        Assert.Equal(2, await RunAsync());

        var userIds = await _ctx.Notifications.Select(x => x.UserId).OrderBy(x => x).ToListAsync();
        Assert.Equal(new[] { _pharmacist.Id, second.Id }.Order(), userIds);
    }

    [Fact]
    public async Task NewPharmacist_GetsWhatOthersAlreadyReceived()
    {
        AddMedicine();
        Assert.Equal(1, await RunAsync());

        var added = AddUser("novi", isPharmacist: true);

        Assert.Equal(1, await RunAsync());
        Assert.Equal(1, await _ctx.Notifications.CountAsync(x => x.UserId == added.Id));
    }

    private async Task<int> RunAsync()
    {
        await _ctx.SaveChangesAsync();
        return await new RunDailyStockCheckCommandHandler(_ctx, _clock)
            .Handle(new RunDailyStockCheckCommand(), CancellationToken.None);
    }

    private MarketUserEntity AddUser(string name, bool isPharmacist, bool isEnabled = true)
    {
        var user = new MarketUserEntity
        {
            Firstname = name,
            Lastname = "Test",
            Email = $"{name}@test.local",
            PasswordHash = "x",
            IsPharmacist = isPharmacist,
            IsPatient = !isPharmacist,
            IsEnabled = isEnabled
        };
        _ctx.Users.Add(user);
        _ctx.SaveChanges();
        return user;
    }

    private MedicineEntity AddMedicine()
    {
        var medicine = new MedicineEntity
        {
            Name = "Testni lijek",
            AtcCode = "A10AB01",
            Form = "tableta",
            Manufacturer = "Test",
            PackageSize = 30,
            Price = 10m,
            MinStockLevel = MinStock
        };
        _ctx.Medicines.Add(medicine);
        _ctx.SaveChanges();
        return medicine;
    }

    private StockBatchEntity AddBatch(MedicineEntity medicine, int quantity, DateOnly expiryDate)
    {
        var batch = new StockBatchEntity
        {
            MedicineId = medicine.Id,
            BatchNumber = Guid.NewGuid().ToString("N"),
            ExpiryDate = expiryDate,
            QuantityReceived = quantity,
            QuantityAvailable = quantity
        };
        _ctx.StockBatches.Add(batch);
        _ctx.SaveChanges();
        return batch;
    }
}
