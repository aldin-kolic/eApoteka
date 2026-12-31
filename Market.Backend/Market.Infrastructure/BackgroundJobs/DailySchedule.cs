namespace Market.Infrastructure.BackgroundJobs;

public static class DailySchedule
{
    /// <summary>
    /// Prvo pokretanje strogo poslije <paramref name="now"/> (lokalno vrijeme). Tačno u zadano vrijeme vraća
    /// sutrašnje, inače bi proces u istom trenutku krenuo ponovo.
    /// </summary>
    public static DateTime GetNextRun(DateTime now, TimeOnly runAt)
    {
        var todayRun = now.Date + runAt.ToTimeSpan();

        return todayRun > now ? todayRun : todayRun.AddDays(1);
    }

    public static DateTime ToUtc(DateTime localTime, TimeZoneInfo zone)
    {
        // Vrijeme koje se u proljeće preskoči (npr. 02:30) ne postoji
        if (zone.IsInvalidTime(localTime))
            localTime = localTime.AddHours(1);

        return TimeZoneInfo.ConvertTimeToUtc(localTime, zone);
    }
}
