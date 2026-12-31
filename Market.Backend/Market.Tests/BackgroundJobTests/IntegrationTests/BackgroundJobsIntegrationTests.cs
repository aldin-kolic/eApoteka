using System.Net;
using System.Net.Http.Json;
using Market.Application.Abstractions;
using Market.Application.Common;
using Market.Application.Modules.BackgroundJobs;
using Market.Application.Modules.BackgroundJobs.Queries.GetStatus;
using Market.Domain.Entities.BackgroundJobs;
using Market.Domain.Entities.Notifications;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;

namespace Market.Tests.BackgroundJobTests.IntegrationTests;

/// <summary>
/// Testovi dijele InMemory bazu s ostalima: svaki krece od prazne evidencije, a na kraju se
/// obrisu i obavijesti koje je napravila prava provjera.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public sealed class BackgroundJobsIntegrationTests(CustomWebApplicationFactory<Program> factory) : IAsyncLifetime
{
    private const string StatusUrl = "/BackgroundJobs/daily-stock-check";
    private const string RunUrl = "/BackgroundJobs/daily-stock-check/run";
    private const string RunsUrl = "/BackgroundJobs/runs";

    private static readonly DateTime Start = new(2026, 10, 19, 6, 0, 0, DateTimeKind.Utc);

    public async Task InitializeAsync()
    {
        // Runner pamti kad je napravljen i zatvara starije redove, pa mora postojati prije testnih redova
        factory.Services.GetRequiredService<IDailyStockCheckRunner>();
        await CleanUpAsync();
    }

    public Task DisposeAsync() => CleanUpAsync();

    [Theory]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData("pharmacist1@eapoteka.local", "Pharmacist123!")]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    public async Task NonAdmin_ReturnsForbidden(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(StatusUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(RunsUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync(RunUrl, null)).StatusCode);
    }

    [Fact]
    public async Task Anonymous_ReturnsUnauthorized()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(StatusUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(RunsUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(RunUrl, null)).StatusCode);
    }

    [Fact]
    public async Task Status_BeforeFirstRun_HasOnlyNextRun()
    {
        var status = await GetStatusAsync();

        Assert.True(status.IsEnabled);
        Assert.False(status.IsRunning);
        Assert.Null(status.LastRun);
        Assert.True(status.NextRunAtUtc > DateTime.UtcNow);
    }

    [Fact]
    public async Task Status_WhileRunning_ShowsLastFinishedRun()
    {
        await AddRunsAsync(
            Run(BackgroundJobStatus.Succeeded, Start),
            Run(BackgroundJobStatus.Failed, Start.AddDays(1)),
            Run(BackgroundJobStatus.Running, Start.AddDays(2)));

        var status = await GetStatusAsync();

        Assert.True(status.IsRunning);
        Assert.Equal(BackgroundJobStatus.Failed, status.LastRun!.Status);
        Assert.Equal(Start.AddDays(1), status.LastRun.StartedAtUtc);
    }

    [Fact]
    public async Task Run_ReturnsResult_AndRecordsIt()
    {
        var admin = await factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsync(RunUrl, null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var run = (await response.Content.ReadFromJsonAsync<BackgroundJobRunDto>())!;
        Assert.Equal(BackgroundJobStatus.Succeeded, run.Status);
        Assert.Equal(BackgroundJobTrigger.Manual, run.Trigger);
        Assert.NotNull(run.CreatedCount);
        Assert.NotNull(run.FinishedAtUtc);

        Assert.Equal(run.Id, Assert.Single((await GetRunsAsync()).Items).Id);
        Assert.Equal(run.Id, (await GetStatusAsync()).LastRun!.Id);
    }

    [Fact]
    public async Task Run_WhileRunning_ReturnsConflict()
    {
        await AddRunsAsync(Run(BackgroundJobStatus.Running, DateTime.UtcNow));
        var admin = await factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsync(RunUrl, null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Provjera zaliha već radi. Sačekajte da završi.",
            (await response.Content.ReadFromJsonAsync<ErrorDto>())!.Message);
        Assert.Single((await GetRunsAsync()).Items);
    }

    [Fact]
    public async Task Runs_AreNewestFirst_AndPaged()
    {
        await AddRunsAsync(
            Run(BackgroundJobStatus.Succeeded, Start.AddDays(1)),
            Run(BackgroundJobStatus.Succeeded, Start.AddDays(2)),
            Run(BackgroundJobStatus.Succeeded, Start));

        var first = await GetRunsAsync("?paging.page=1&paging.pageSize=2");
        var second = await GetRunsAsync("?paging.page=2&paging.pageSize=2");

        Assert.Equal(3, first.TotalItems);
        Assert.Equal([Start.AddDays(2), Start.AddDays(1)], first.Items.Select(x => x.StartedAtUtc));
        Assert.Equal([Start], second.Items.Select(x => x.StartedAtUtc));
    }

    [Fact]
    public async Task Runs_FilterByStatus()
    {
        await AddRunsAsync(
            Run(BackgroundJobStatus.Succeeded, Start),
            Run(BackgroundJobStatus.Failed, Start.AddDays(1)));

        var failed = await GetRunsAsync("?status=Failed");

        Assert.Equal(1, failed.TotalItems);
        Assert.Equal(BackgroundJobStatus.Failed, Assert.Single(failed.Items).Status);
    }

    [Fact]
    public async Task Runs_UnknownStatus_ReturnsBadRequest()
    {
        var admin = await factory.GetAuthenticatedClientAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync(RunsUrl + "?status=Nepoznat")).StatusCode);
    }

    private async Task<GetDailyStockCheckStatusQueryDto> GetStatusAsync()
    {
        var admin = await factory.GetAuthenticatedClientAsync();
        return (await admin.GetFromJsonAsync<GetDailyStockCheckStatusQueryDto>(StatusUrl))!;
    }

    private async Task<PageResult<BackgroundJobRunDto>> GetRunsAsync(string query = "")
    {
        var admin = await factory.GetAuthenticatedClientAsync();
        return (await admin.GetFromJsonAsync<PageResult<BackgroundJobRunDto>>(RunsUrl + query))!;
    }

    private static BackgroundJobRunEntity Run(BackgroundJobStatus status, DateTime startedAtUtc) => new()
    {
        JobName = BackgroundJobRunEntity.JobNames.DailyStockCheck,
        Trigger = BackgroundJobTrigger.Scheduled,
        Status = status,
        StartedAtUtc = startedAtUtc,
        FinishedAtUtc = status == BackgroundJobStatus.Running ? null : startedAtUtc.AddSeconds(1)
    };

    private async Task AddRunsAsync(params BackgroundJobRunEntity[] runs)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        db.BackgroundJobRuns.AddRange(runs);
        await db.SaveChangesAsync();
    }

    private async Task CleanUpAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        db.BackgroundJobRuns.RemoveRange(await db.BackgroundJobRuns.ToListAsync());
        db.Notifications.RemoveRange(await db.Notifications
            .Where(x => x.Type == NotificationType.LowStock || x.Type == NotificationType.BatchExpiring)
            .ToListAsync());
        await db.SaveChangesAsync();
    }
}
