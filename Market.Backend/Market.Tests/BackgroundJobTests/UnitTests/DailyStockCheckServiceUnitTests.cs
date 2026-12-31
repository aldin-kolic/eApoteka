using Market.Application.Abstractions;
using Market.Domain.Entities.BackgroundJobs;
using Market.Infrastructure;
using Market.Infrastructure.BackgroundJobs;
using Market.Shared.Options;
using Market.Tests.ConfigurationTests.UnitTests;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.BackgroundJobTests.UnitTests;

public sealed class DailyStockCheckServiceUnitTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly WaitingClock _clock = new(new DateTimeOffset(2026, 10, 19, 6, 0, 0, TimeSpan.Zero));
    private readonly FakeRunner _runner = new();

    [Fact]
    public async Task RunsAtStartup_ThenEveryDayAtConfiguredTime()
    {
        using var service = await StartAsync();
        Assert.Equal(1, _runner.Calls);

        // 06:59:59: jos nije vrijeme
        _clock.Advance(new TimeSpan(0, 59, 59));
        Assert.Equal(1, _runner.Calls);

        await AdvanceToNextRunAsync(TimeSpan.FromSeconds(1));
        Assert.Equal(2, _runner.Calls);

        await AdvanceToNextRunAsync(TimeSpan.FromHours(24));
        Assert.Equal(3, _runner.Calls);

        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task FirstRunIsStartup_NextOnesAreScheduled()
    {
        using var service = await StartAsync();
        await AdvanceToNextRunAsync(TimeSpan.FromHours(1));

        Assert.Equal([BackgroundJobTrigger.Startup, BackgroundJobTrigger.Scheduled], _runner.Triggers);

        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task AlreadyRunning_SkipsOnlyThatTerm()
    {
        _runner.AlreadyRunning = true;
        using var service = await StartAsync();
        await AdvanceToNextRunAsync(TimeSpan.FromHours(1));

        Assert.Equal(2, _runner.Calls);
        Assert.False(service.ExecuteTask!.IsCompleted);

        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task FailedCheck_DoesNotStopNextOnes()
    {
        _runner.Fail = true;
        using var service = await StartAsync();
        await AdvanceToNextRunAsync(TimeSpan.FromHours(1));

        _runner.Fail = false;
        await AdvanceToNextRunAsync(TimeSpan.FromHours(24));

        Assert.Equal(3, _runner.Calls);
        Assert.False(service.ExecuteTask!.IsCompleted);

        await service.StopAsync(CancellationToken.None);
    }

    [Theory]
    [InlineData("2026-10-24T06:00:00Z", 25)] // jesen: sat se vraca u noci 24/25.10.
    [InlineData("2027-03-27T07:00:00Z", 23)] // proljece: sat se pomjera naprijed u noci 27/28.3.
    public async Task ClockChange_KeepsLocalTime(string startUtc, int hoursUntilNextRun)
    {
        _clock.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo"));
        _clock.SetUtcNow(DateTimeOffset.Parse(startUtc, System.Globalization.CultureInfo.InvariantCulture));

        // Start je tacno u 08:00 po lokalnom vremenu
        using var service = await StartAsync("08:00");

        _clock.Advance(TimeSpan.FromHours(hoursUntilNextRun) - TimeSpan.FromSeconds(1));
        Assert.Equal(1, _runner.Calls);

        await AdvanceToNextRunAsync(TimeSpan.FromSeconds(1));
        Assert.Equal(2, _runner.Calls);
        Assert.Equal(8, _clock.GetLocalNow().Hour);

        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task SkippedLocalTime_DoesNotBreakTheProcess()
    {
        _clock.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo"));
        _clock.SetUtcNow(new DateTimeOffset(2027, 3, 27, 12, 0, 0, TimeSpan.Zero)); // 13:00; 28.3. u 02:30 ne postoji

        using var service = await StartAsync("02:30");
        await AdvanceToNextRunAsync(new TimeSpan(13, 30, 0)); // 28.3. u 03:30

        Assert.Equal(2, _runner.Calls);

        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task Stop_EndsWaitingWithoutError()
    {
        using var service = await StartAsync();

        await service.StopAsync(CancellationToken.None).WaitAsync(Timeout);

        Assert.False(service.ExecuteTask!.IsFaulted);
        Assert.Equal(1, _runner.Calls);
    }

    [Fact]
    public async Task Disabled_NeverRuns()
    {
        using var service = CreateService(new DailyStockCheckOptions { Enabled = false });

        await service.StartAsync(CancellationToken.None);
        await service.ExecuteTask!.WaitAsync(Timeout);

        Assert.Equal(0, _runner.Calls);
        Assert.Equal(0, _runner.CallsBeforeClosingStaleRuns);
    }

    [Fact]
    public async Task StaleRunsAreClosedBeforeFirstCheck()
    {
        using var service = await StartAsync();

        Assert.Equal(0, _runner.CallsBeforeClosingStaleRuns);

        await service.StopAsync(CancellationToken.None);
    }

    [Theory]
    [InlineData("Development", true)]
    [InlineData("IntegrationTests", false)]
    public void IsRegisteredEverywhereExceptInIntegrationTests(string environmentName, bool expected)
    {
        var services = new ServiceCollection()
            .AddInfrastructure(new ConfigurationBuilder().Build(), new FakeHostEnvironment(environmentName));

        Assert.Equal(expected, services.Any(x =>
            x.ServiceType == typeof(IHostedService) && x.ImplementationType == typeof(DailyStockCheckService)));
    }

    private DailyStockCheckService CreateService(DailyStockCheckOptions options) => new(
        _runner,
        Options.Create(options),
        _clock,
        NullLogger<DailyStockCheckService>.Instance);

    private async Task<DailyStockCheckService> StartAsync(string time = "07:00")
    {
        var service = CreateService(new DailyStockCheckOptions { Time = time });
        await service.StartAsync(CancellationToken.None);
        await _clock.WaitForTimerAsync();
        return service;
    }

    /// <summary>Pomjeri sat i sacekaj da provjera zavrsi, tj. da proces pocne cekati sljedeci termin.</summary>
    private async Task AdvanceToNextRunAsync(TimeSpan time)
    {
        _clock.Advance(time);
        await _clock.WaitForTimerAsync();
    }

    private sealed class FakeRunner : IDailyStockCheckRunner
    {
        public List<BackgroundJobTrigger> Triggers { get; } = [];
        public int Calls => Triggers.Count;
        public bool Fail { get; set; }
        public bool AlreadyRunning { get; set; }
        public int? CallsBeforeClosingStaleRuns { get; private set; }

        public Task<BackgroundJobRunEntity?> RunAsync(BackgroundJobTrigger trigger)
        {
            Triggers.Add(trigger);
            ThrowIfFailing();
            return Task.FromResult(AlreadyRunning ? null : new BackgroundJobRunEntity());
        }

        public Task CloseStaleRunsAsync()
        {
            CallsBeforeClosingStaleRuns ??= Calls;
            ThrowIfFailing();
            return Task.CompletedTask;
        }

        private void ThrowIfFailing()
        {
            if (Fail)
                throw new InvalidOperationException("Baza nije dostupna.");
        }
    }

    /// <summary>Lazni sat koji javi kad proces pocne cekati, pa testu ne treba Thread.Sleep.</summary>
    private sealed class WaitingClock(DateTimeOffset start) : FakeTimeProvider(start)
    {
        private readonly SemaphoreSlim _timerCreated = new(0);

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = base.CreateTimer(callback, state, dueTime, period);
            _timerCreated.Release();
            return timer;
        }

        public async Task WaitForTimerAsync() =>
            Assert.True(await _timerCreated.WaitAsync(Timeout), "Proces nije poceo cekati sljedeci termin.");
    }
}
