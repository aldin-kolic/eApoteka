using System.Globalization;
using Market.Infrastructure.BackgroundJobs;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.BackgroundJobTests.UnitTests;

public sealed class DailyStockCheckScheduleUnitTests
{
    [Theory]
    [InlineData("2027-01-10T05:00:00Z", "07:00", "2027-01-10T06:00:00Z")] // zima: UTC+1
    [InlineData("2027-01-10T06:00:00Z", "07:00", "2027-01-11T06:00:00Z")] // tacno u termin -> sutra
    [InlineData("2027-07-10T04:00:00Z", "07:00", "2027-07-10T05:00:00Z")] // ljeto: UTC+2
    [InlineData("2027-03-27T12:00:00Z", "02:30", "2027-03-28T01:30:00Z")] // 02:30 se preskace -> 03:30
    public void NextRun_IsLocalTimeConvertedToUtc(string nowUtc, string time, string expectedUtc)
    {
        var next = Create(nowUtc, new DailyStockCheckOptions { Time = time }).GetNextRunAtUtc();

        Assert.Equal(Parse(expectedUtc).UtcDateTime, next);
        Assert.Equal(DateTimeKind.Utc, next!.Value.Kind);
    }

    [Fact]
    public void Disabled_HasNoNextRun()
    {
        var schedule = Create("2027-01-10T05:00:00Z", new DailyStockCheckOptions { Enabled = false });

        Assert.False(schedule.IsEnabled);
        Assert.Null(schedule.GetNextRunAtUtc());
    }

    private static DailyStockCheckSchedule Create(string nowUtc, DailyStockCheckOptions options)
    {
        var clock = new FakeTimeProvider(Parse(nowUtc));
        clock.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo"));

        return new DailyStockCheckSchedule(Options.Create(options), clock);
    }

    private static DateTimeOffset Parse(string value) => DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
}
