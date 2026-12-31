using System.Globalization;
using Market.Infrastructure.BackgroundJobs;

namespace Market.Tests.BackgroundJobTests.UnitTests;

public class DailyScheduleUnitTests
{
    [Theory]
    [InlineData("2026-10-19 06:59:59", "07:00", "2026-10-19 07:00:00")] // prije vremena: danas
    [InlineData("2026-10-19 07:00:00", "07:00", "2026-10-20 07:00:00")] // tacno u vrijeme: sutra
    [InlineData("2026-10-19 07:00:01", "07:00", "2026-10-20 07:00:00")] // poslije vremena: sutra
    [InlineData("2026-12-31 08:00:00", "07:00", "2027-01-01 07:00:00")] // prelaz u novu godinu
    [InlineData("2028-02-28 08:00:00", "07:00", "2028-02-29 07:00:00")] // prestupna godina
    [InlineData("2026-10-19 00:00:00", "00:00", "2026-10-20 00:00:00")] // ponoc
    [InlineData("2026-10-24 08:00:00", "07:00", "2026-10-25 07:00:00")] // noc pomjeranja sata: i dalje 07:00
    public void GetNextRun_ReturnsFirstRunAfterNow(string now, string runAt, string expected)
    {
        var result = DailySchedule.GetNextRun(Parse(now), TimeOnly.Parse(runAt, CultureInfo.InvariantCulture));

        Assert.Equal(Parse(expected), result);
    }

    private static DateTime Parse(string value) => DateTime.Parse(value, CultureInfo.InvariantCulture);
}
