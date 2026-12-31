using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Stock.Commands.RunDailyCheck;
using Market.Domain.Entities.BackgroundJobs;
using Market.Domain.Entities.Notifications;
using Market.Infrastructure.BackgroundJobs;
using Market.Infrastructure.Database.Configurations.BackgroundJobs;
using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.BackgroundJobTests.UnitTests;

public sealed class DailyStockCheckRunnerUnitTests : IDisposable
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 19, 7, 0, 0, TimeSpan.Zero));
    private readonly FakeLifetime _lifetime = new();
    private readonly SaveFailure _saveFailure = new();
    private readonly ServiceProvider _provider;
    private readonly DailyStockCheckRunner _runner;

    /// <summary>Zamjena za pravu provjeru; dobije DbContext u kojem provjera radi.</summary>
    private Func<IAppDbContext, CancellationToken, Task<int>> _check = (_, _) => Task.FromResult(0);

    private DateTime Now => _clock.GetUtcNow().UtcDateTime;

    public DailyStockCheckRunnerUnitTests()
    {
        var databaseName = Guid.NewGuid().ToString();

        _provider = new ServiceCollection()
            .AddSingleton<TimeProvider>(_clock)
            .AddDbContext<DatabaseContext>(o => o.UseInMemoryDatabase(databaseName).AddInterceptors(_saveFailure))
            .AddScoped<IAppDbContext>(sp => sp.GetRequiredService<DatabaseContext>())
            .AddTransient<IMediator, Mediator>()
            .AddTransient<ISender>(sp => sp.GetRequiredService<IMediator>())
            .AddTransient<IRequestHandler<RunDailyStockCheckCommand, int>>(sp =>
                new FakeHandler(ct => _check(sp.GetRequiredService<IAppDbContext>(), ct)))
            .BuildServiceProvider(validateScopes: true);

        _runner = new DailyStockCheckRunner(
            _provider.GetRequiredService<IServiceScopeFactory>(),
            _lifetime,
            _clock,
            NullLogger<DailyStockCheckRunner>.Instance);
    }

    public void Dispose() => _provider.Dispose();

    [Fact]
    public async Task Success_IsRecordedWithCountAndTimes()
    {
        var startedAt = Now;
        _check = (_, _) =>
        {
            _clock.Advance(TimeSpan.FromSeconds(5));
            return Task.FromResult(3);
        };

        await _runner.RunAsync(BackgroundJobTrigger.Manual);

        var run = Assert.Single(await GetRunsAsync());
        Assert.Equal(BackgroundJobRunEntity.JobNames.DailyStockCheck, run.JobName);
        Assert.Equal(BackgroundJobTrigger.Manual, run.Trigger);
        Assert.Equal(BackgroundJobStatus.Succeeded, run.Status);
        Assert.Equal(startedAt, run.StartedAtUtc);
        Assert.Equal(startedAt.AddSeconds(5), run.FinishedAtUtc);
        Assert.Equal(3, run.CreatedCount);
        Assert.Null(run.ErrorMessage);
    }

    [Fact]
    public async Task WhileRunning_RowIsVisibleAndSecondRunIsRejected()
    {
        var finish = new TaskCompletionSource<int>();
        _check = (_, _) => finish.Task;

        var first = _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        var running = Assert.Single(await GetRunsAsync());
        Assert.Equal(BackgroundJobStatus.Running, running.Status);
        Assert.Null(running.FinishedAtUtc);

        // Vrijeme prolazi: provjera koja jos radi ne smije biti proglasena prekinutom
        _clock.Advance(TimeSpan.FromHours(1));
        Assert.Null(await _runner.RunAsync(BackgroundJobTrigger.Manual));

        finish.SetResult(1);
        Assert.Equal(BackgroundJobStatus.Succeeded, (await first)!.Status);
        Assert.Single(await GetRunsAsync());
    }

    [Fact]
    public async Task UnexpectedError_IsRecordedWithoutDetails_AndNextRunWorks()
    {
        _check = (_, _) => throw new InvalidOperationException("Login failed for user 'sa'.");
        await _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        _check = (_, _) => Task.FromResult(2);
        await _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        var runs = await GetRunsAsync();
        Assert.Equal([BackgroundJobStatus.Failed, BackgroundJobStatus.Succeeded], runs.Select(x => x.Status));
        Assert.Equal(DailyStockCheckRunner.UnexpectedErrorMessage, runs[0].ErrorMessage);
        Assert.NotNull(runs[0].FinishedAtUtc);
        Assert.Null(runs[0].CreatedCount);
    }

    [Fact]
    public async Task OwnErrorMessage_IsShown_ShortenedToColumnLength()
    {
        const int max = BackgroundJobRunEntity.Constraints.ErrorMessageMaxLength;
        _check = (_, _) => throw new MarketNotFoundException(new string('a', max + 1));

        await _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        Assert.Equal(new string('a', max), Assert.Single(await GetRunsAsync()).ErrorMessage);
    }

    [Fact]
    public async Task FailedCheck_DoesNotSaveItsNotifications()
    {
        _check = (db, _) =>
        {
            db.Notifications.Add(new NotificationEntity { UserId = 1, Type = NotificationType.LowStock, Subject = "Lijek" });
            throw new InvalidOperationException();
        };

        await _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        await using var scope = _provider.CreateAsyncScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<DatabaseContext>().Notifications.AnyAsync());
        Assert.Equal(BackgroundJobStatus.Failed, Assert.Single(await GetRunsAsync()).Status);
    }

    [Fact]
    public async Task Shutdown_IsRecordedAsInterrupted()
    {
        _check = async (_, ct) =>
        {
            _lifetime.StopApplication();
            await Task.Delay(Timeout.Infinite, ct);
            return 0;
        };

        await _runner.RunAsync(BackgroundJobTrigger.Scheduled).WaitAsync(TimeSpan.FromSeconds(10));

        var run = Assert.Single(await GetRunsAsync());
        Assert.Equal(BackgroundJobStatus.Failed, run.Status);
        Assert.Equal(DailyStockCheckRunner.InterruptedMessage, run.ErrorMessage);
    }

    [Fact]
    public async Task RowFromPreviousAppStart_IsClosed_AndDoesNotBlock()
    {
        await AddRunningAsync(BackgroundJobRunEntity.JobNames.DailyStockCheck, Now.AddMinutes(-10));

        Assert.NotNull(await _runner.RunAsync(BackgroundJobTrigger.Startup));

        var runs = await GetRunsAsync();
        Assert.Equal([BackgroundJobStatus.Failed, BackgroundJobStatus.Succeeded], runs.Select(x => x.Status));
        Assert.Equal(DailyStockCheckRunner.InterruptedMessage, runs[0].ErrorMessage);
        Assert.Equal(Now, runs[0].FinishedAtUtc);
    }

    [Fact]
    public async Task CloseStaleRuns_LeavesOtherJobsAlone()
    {
        await AddRunningAsync("DrugiProces", Now.AddMinutes(-10));

        await _runner.CloseStaleRunsAsync();

        Assert.Equal(BackgroundJobStatus.Running, Assert.Single(await GetRunsAsync()).Status);
    }

    [Fact]
    public async Task UnsavedFinish_IsSavedBeforeNextRun()
    {
        _check = (_, _) =>
        {
            _saveFailure.Enabled = true;
            return Task.FromResult(4);
        };
        await _runner.RunAsync(BackgroundJobTrigger.Scheduled);

        _saveFailure.Enabled = false;
        Assert.Equal(BackgroundJobStatus.Running, Assert.Single(await GetRunsAsync()).Status);

        _check = (_, _) => Task.FromResult(0);
        Assert.NotNull(await _runner.RunAsync(BackgroundJobTrigger.Scheduled));

        var runs = await GetRunsAsync();
        Assert.All(runs, x => Assert.Equal(BackgroundJobStatus.Succeeded, x.Status));
        Assert.Equal([4, 0], runs.Select(x => x.CreatedCount!.Value));
    }

    /// <summary>InMemory baza ne provjerava indeks, pa se ovdje provjerava bar da postoji i da vazi za Running.</summary>
    [Fact]
    public async Task Database_AllowsOneRunningRowPerJob()
    {
        await using var scope = _provider.CreateAsyncScope();
        var index = scope.ServiceProvider.GetRequiredService<DatabaseContext>().Model
            .FindEntityType(typeof(BackgroundJobRunEntity))!
            .GetIndexes()
            .Single(x => x.GetDatabaseName() == BackgroundJobRunConfiguration.SingleRunningIndexName);

        Assert.True(index.IsUnique);
        Assert.Equal([nameof(BackgroundJobRunEntity.JobName)], index.Properties.Select(x => x.Name));
        Assert.Equal($"[Status] = {(int)BackgroundJobStatus.Running} AND [IsDeleted] = 0", index.GetFilter());
    }

    private async Task<List<BackgroundJobRunEntity>> GetRunsAsync()
    {
        await using var scope = _provider.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<DatabaseContext>().BackgroundJobRuns
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    private async Task AddRunningAsync(string jobName, DateTime startedAtUtc)
    {
        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        db.BackgroundJobRuns.Add(new BackgroundJobRunEntity
        {
            JobName = jobName,
            Trigger = BackgroundJobTrigger.Scheduled,
            Status = BackgroundJobStatus.Running,
            StartedAtUtc = startedAtUtc
        });
        await db.SaveChangesAsync();
    }

    private sealed class FakeHandler(Func<CancellationToken, Task<int>> check) : IRequestHandler<RunDailyStockCheckCommand, int>
    {
        public Task<int> Handle(RunDailyStockCheckCommand request, CancellationToken cancellationToken) => check(cancellationToken);
    }

    private sealed class FakeLifetime : IHostApplicationLifetime
    {
        private readonly CancellationTokenSource _stopping = new();

        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => _stopping.Token;
        public CancellationToken ApplicationStopped => CancellationToken.None;

        public void StopApplication() => _stopping.Cancel();
    }

    private sealed class SaveFailure : SaveChangesInterceptor
    {
        public bool Enabled { get; set; }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) =>
            Enabled ? throw new DbUpdateException("Baza nije dostupna.") : ValueTask.FromResult(result);
    }
}
