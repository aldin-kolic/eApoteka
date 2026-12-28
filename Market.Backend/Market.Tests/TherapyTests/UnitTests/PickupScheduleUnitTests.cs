using Market.Application.Modules.Therapies;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Therapies;

namespace Market.Tests.TherapyTests.UnitTests;

public class PickupScheduleUnitTests
{
    private static readonly DateOnly Start = new(2026, 12, 1);

    private static TherapyItemEntity Item(string dosage, int days, int packageSize, int? unitsPerPiece = null) => new()
    {
        Dosage = dosage,
        BoxesNeeded = BoxCalculator.Calculate(dosage, days, packageSize, unitsPerPiece),
        Medicine = new MedicineEntity { PackageSize = packageSize, UnitsPerPiece = unitsPerPiece }
    };

    /// <summary>Podizanja kao (dan terapije, broj kutija); dan 0 je prvi dan.</summary>
    private static int Allowed(TherapyItemEntity item, int days, int day, params (int Day, int Boxes)[] pickups) =>
        PickupSchedule.AllowedBoxes(item, Start, days, ToPickups(pickups), Start.AddDays(day));

    private static (int Day, int Boxes)[] Upcoming(TherapyItemEntity item, int days, int day, params (int Day, int Boxes)[] pickups) =>
        PickupSchedule.Upcoming(item, Start, days, ToPickups(pickups), Start.AddDays(day))
            .Select(x => (x.Date.DayNumber - Start.DayNumber, x.Boxes)).ToArray();

    private static Pickup[] ToPickups((int Day, int Boxes)[] pickups) =>
        pickups.Select(x => new Pickup(Start.AddDays(x.Day), x.Boxes)).ToArray();

    // ---------------------------------------------------------------- Propušten mjesec

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    [InlineData(60)]
    [InlineData(89)]
    public void NothingPickedUpBefore_OnlyCurrentMonth(int day) =>
        Assert.Equal(1, Allowed(Item("1-0-0", 90, 30), 90, day));

    [Fact]
    public void SkippedMonth_IsNotAddedToNextOne() =>
        Assert.Equal(2, Allowed(Item("1-0-1", 90, 30), 90, 60, (0, 2)));

    // ---------------------------------------------------------------- Redovno podizanje

    [Fact]
    public void AlreadyPickedUpThisMonth_NothingUntilNextMonth()
    {
        var item = Item("1-0-0", 90, 30);

        Assert.Equal(0, Allowed(item, 90, 0, (0, 1)));
        Assert.Equal(0, Allowed(item, 90, 29, (0, 1)));
        Assert.Equal(1, Allowed(item, 90, 30, (0, 1)));
    }

    [Fact]
    public void PartOfMonthPickedUp_RestIsAllowed() =>
        Assert.Equal(1, Allowed(Item("1-0-1", 90, 30), 90, 10, (0, 1)));

    [Fact]
    public void PackageOf28_LeftoverIsUsed()
    {
        var item = Item("1-0-0", 90, 28);

        Assert.Equal(2, Allowed(item, 90, 0));
        Assert.Equal(1, Allowed(item, 90, 30, (0, 2)));
        Assert.Equal(1, Allowed(item, 90, 60, (0, 2), (30, 1)));
    }

    [Fact]
    public void PackageOf28_AfterSkippedMonths_NoLeftover() =>
        Assert.Equal(2, Allowed(Item("1-0-0", 90, 28), 90, 60));

    [Fact]
    public void OneInsulinBoxCoversWholeTherapy()
    {
        var item = Item("0-0-10", 90, 5, 300);

        Assert.Equal(1, Allowed(item, 90, 0));
        Assert.Equal(0, Allowed(item, 90, 30, (0, 1)));
        Assert.Equal(1, Allowed(item, 90, 60)); // propušteno, pa ipak mora dobiti kutiju
    }

    // ---------------------------------------------------------------- Granice

    [Theory]
    [InlineData(-1)]
    [InlineData(90)]
    public void NotStartedOrFinished_Nothing(int day) =>
        Assert.Equal(0, Allowed(Item("1-0-0", 90, 30), 90, day));

    [Fact]
    public void LastMonthShorterThan30Days()
    {
        var item = Item("1-0-1", 45, 30);

        Assert.Equal(2, Allowed(item, 45, 0));
        Assert.Equal(1, Allowed(item, 45, 30, (0, 2)));
    }

    [Fact]
    public void SmallerPackageLater_NeverMoreThanPrescribed()
    {
        var item = Item("1-0-0", 90, 30);
        item.Medicine.PackageSize = 7;

        Assert.Equal(3, Allowed(item, 90, 0));
        Assert.Equal(0, Allowed(item, 90, 30, (0, 3)));
    }

    // ---------------------------------------------------------------- Preostalo i sljedeće podizanje

    [Theory]
    [InlineData("1-0-1", 90, 30, null)]
    [InlineData("1-0-0", 90, 28, null)]
    [InlineData("1-0-1", 90, 28, null)]
    [InlineData("1-0-0", 45, 30, null)]
    [InlineData("1-0-0", 1, 30, null)]
    [InlineData("12-0-20", 90, 5, 300)]
    [InlineData("0-0-20", 90, 3, 450)]
    public void Upcoming_NewTherapy_SumIsAllPrescribedBoxes(string dosage, int days, int packageSize, int? unitsPerPiece)
    {
        var item = Item(dosage, days, packageSize, unitsPerPiece);

        Assert.Equal(item.BoxesNeeded, Upcoming(item, days, 0).Sum(x => x.Boxes));
    }

    [Fact]
    public void Upcoming_BeforeStart_FirstIsStartDate() =>
        Assert.Equal([(0, 1), (30, 1), (60, 1)], Upcoming(Item("1-0-0", 90, 30), 90, -5));

    [Fact]
    public void Upcoming_SkippedMonthIsNotCounted() =>
        Assert.Equal([(40, 1), (60, 1)], Upcoming(Item("1-0-0", 90, 30), 90, 40));

    [Fact]
    public void Upcoming_AlreadyPickedUp_StartsNextMonth() =>
        Assert.Equal([(30, 1), (60, 1)], Upcoming(Item("1-0-0", 90, 30), 90, 5, (0, 1)));

    [Fact]
    public void Upcoming_FinishedTherapy_IsEmpty() =>
        Assert.Empty(Upcoming(Item("1-0-0", 90, 30), 90, 90));
}
