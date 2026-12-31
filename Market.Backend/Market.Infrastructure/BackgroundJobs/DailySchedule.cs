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
}
