using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.Register;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Notifications;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.NotificationTests.IntegrationTests;

/// <summary>
/// Endpointi /Notifications: svaki prijavljeni korisnik, uvijek samo svoje obavijesti.
/// Svaki test registruje nove korisnike, pa ne zavisi od seeda i drugih testova.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class NotificationsIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private const string Url = "/Notifications";

    private async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private async Task<(HttpClient Client, int UserId)> RegisterAsync()
    {
        var client = factory.CreateClient();
        var email = $"obavijesti-{Guid.NewGuid():N}@eapoteka.local";
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            Firstname = "Test",
            Lastname = "Obavijesti",
            Email = email,
            Password = "Patient123!"
        });
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<RegisterCommandDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        return (client, await QueryAsync(db => db.Users.Where(x => x.Email == email).Select(x => x.Id).SingleAsync()));
    }

    private Task<int> AddAsync(int userId, string subject = "Lijek", bool isRead = false) => QueryAsync(async db =>
    {
        var notification = new NotificationEntity
        {
            UserId = userId,
            Type = NotificationType.TherapyRequestApproved,
            Subject = subject,
            IsRead = isRead
        };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
        return notification.Id;
    });

    private Task<bool> IsReadAsync(int id) =>
        QueryAsync(db => db.Notifications.Where(x => x.Id == id).Select(x => x.IsRead).SingleAsync());

    private static async Task<PageResult<ListNotificationsQueryDto>> ListAsync(HttpClient client, string queryString = "") =>
        (await client.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(Url + queryString))!;

    private static async Task<int> UnreadCountAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<GetUnreadNotificationsCountQueryDto>($"{Url}/unread-count"))!.Count;

    private static Task<HttpResponseMessage> ReadAsync(HttpClient client, int id) => client.PutAsync($"{Url}/{id}/read", null);

    private static Task<HttpResponseMessage> ReadAllAsync(HttpClient client) => client.PutAsync($"{Url}/read-all", null);

    // ---------------------------------------------------------------- Pristup

    [Fact]
    public async Task AllEndpoints_WithoutToken_Return401()
    {
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"{Url}/unread-count")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await ReadAsync(client, 1)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await ReadAllAsync(client)).StatusCode);
    }

    [Theory]
    [InlineData("patient1@eapoteka.local", "Patient123!")]
    [InlineData("doctor1@eapoteka.local", "Doctor123!")]
    [InlineData(CustomWebApplicationFactory<Program>.PharmacistEmail, CustomWebApplicationFactory<Program>.PharmacistPassword)]
    [InlineData(CustomWebApplicationFactory<Program>.AdminEmail, CustomWebApplicationFactory<Program>.AdminPassword)]
    public async Task ListAndCount_AnyRole_Return200(string email, string password)
    {
        var client = await factory.GetAuthenticatedClientAsync(email, password);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(Url)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Url}/unread-count")).StatusCode);
    }

    // ---------------------------------------------------------------- Lista i broj

    [Fact]
    public async Task ListAndCount_ReturnOnlyOwn()
    {
        var (client, userId) = await RegisterAsync();
        var (_, otherUserId) = await RegisterAsync();
        var ownId = await AddAsync(userId, "Moj lijek");
        await AddAsync(otherUserId, "Tuđi lijek");

        var page = await ListAsync(client);

        var item = Assert.Single(page.Items);
        Assert.Equal((ownId, "Moj lijek", false), (item.Id, item.Subject, item.IsRead));
        Assert.Equal(1, await UnreadCountAsync(client));
    }

    [Fact]
    public async Task List_NewestFirst_WithPaging()
    {
        var (client, userId) = await RegisterAsync();
        var ids = new List<int>();
        for (var i = 0; i < 3; i++)
            ids.Add(await AddAsync(userId));

        var first = await ListAsync(client, "?Paging.Page=1&Paging.PageSize=2");
        var second = await ListAsync(client, "?Paging.Page=2&Paging.PageSize=2");

        Assert.Equal(3, first.TotalItems);
        Assert.Equal([ids[2], ids[1]], first.Items.Select(x => x.Id));
        Assert.Equal([ids[0]], second.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task UnreadOnlyAndCount_SkipReadNotifications()
    {
        var (client, userId) = await RegisterAsync();
        await AddAsync(userId, isRead: true);
        var unreadId = await AddAsync(userId);

        Assert.Equal(2, (await ListAsync(client)).TotalItems);
        Assert.Equal(unreadId, Assert.Single((await ListAsync(client, "?UnreadOnly=true")).Items).Id);
        Assert.Equal(1, await UnreadCountAsync(client));
    }

    [Fact]
    public async Task List_TypeIsSentAsText()
    {
        var (client, userId) = await RegisterAsync();
        await AddAsync(userId);

        Assert.Contains("\"TherapyRequestApproved\"", await client.GetStringAsync(Url));
    }

    [Fact]
    public async Task List_PatientNotification_HasNoMedicineOrBatch()
    {
        var (client, userId) = await RegisterAsync();
        await AddAsync(userId);

        var item = Assert.Single((await ListAsync(client)).Items);

        Assert.Null(item.MedicineId);
        Assert.Null(item.BatchNumber);
        Assert.Null(item.ExpiryDate);
    }

    [Fact]
    public async Task List_StockNotifications_HaveMedicineAndBatch_EvenAfterTheyAreDeleted()
    {
        var (client, userId) = await RegisterAsync();
        var expiryDate = new DateOnly(2030, 5, 31);
        var medicineId = await QueryAsync(async db =>
        {
            var medicine = new MedicineEntity { Name = "Lijek za obavijest" };
            var batch = new StockBatchEntity { Medicine = medicine, BatchNumber = "OB-1", ExpiryDate = expiryDate };
            db.Notifications.AddRange(
                new NotificationEntity { UserId = userId, Type = NotificationType.BatchExpiring, Subject = medicine.Name, Medicine = medicine, StockBatch = batch },
                new NotificationEntity { UserId = userId, Type = NotificationType.LowStock, Subject = medicine.Name, Medicine = medicine });
            await db.SaveChangesAsync();
            return medicine.Id;
        });

        await AssertItemsAsync();

        await QueryAsync(async db =>
        {
            db.StockBatches.RemoveRange(await db.StockBatches.Where(x => x.MedicineId == medicineId).ToListAsync());
            db.Medicines.Remove(await db.Medicines.SingleAsync(x => x.Id == medicineId));
            return await db.SaveChangesAsync();
        });

        await AssertItemsAsync();

        async Task AssertItemsAsync()
        {
            var items = (await ListAsync(client)).Items;
            Assert.Equal(2, items.Count);

            var expiring = items.Single(x => x.Type == NotificationType.BatchExpiring);
            Assert.Equal((medicineId, "OB-1", expiryDate), (expiring.MedicineId, expiring.BatchNumber, expiring.ExpiryDate));

            var lowStock = items.Single(x => x.Type == NotificationType.LowStock);
            Assert.Equal(medicineId, lowStock.MedicineId);
            Assert.Null(lowStock.BatchNumber);
            Assert.Null(lowStock.ExpiryDate);
        }
    }

    [Fact]
    public async Task List_DeletedNotification_IsNotReturned()
    {
        var (client, userId) = await RegisterAsync();
        var id = await AddAsync(userId);
        await QueryAsync(async db =>
        {
            db.Notifications.Remove(await db.Notifications.SingleAsync(x => x.Id == id));
            return await db.SaveChangesAsync();
        });

        Assert.Empty((await ListAsync(client)).Items);
    }

    // ---------------------------------------------------------------- Označavanje kao pročitano

    [Fact]
    public async Task MarkAsRead_ChangesOnlyThatOne_AndRepeatedCallReturns204()
    {
        var (client, userId) = await RegisterAsync();
        var firstId = await AddAsync(userId);
        var secondId = await AddAsync(userId);

        Assert.Equal(HttpStatusCode.NoContent, (await ReadAsync(client, firstId)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await ReadAsync(client, firstId)).StatusCode);

        Assert.True(await IsReadAsync(firstId));
        Assert.False(await IsReadAsync(secondId));
        Assert.Equal(1, await UnreadCountAsync(client));
    }

    [Fact]
    public async Task MarkAsRead_AnotherUsersOrUnknown_Returns404AndChangesNothing()
    {
        var (client, _) = await RegisterAsync();
        var (_, otherUserId) = await RegisterAsync();
        var otherId = await AddAsync(otherUserId);

        Assert.Equal(HttpStatusCode.NotFound, (await ReadAsync(client, otherId)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ReadAsync(client, 999_999)).StatusCode);
        Assert.False(await IsReadAsync(otherId));
    }

    [Fact]
    public async Task MarkAllAsRead_ChangesOnlyOwn_AndWorksWhenNothingIsUnread()
    {
        var (client, userId) = await RegisterAsync();
        var (otherClient, otherUserId) = await RegisterAsync();
        await AddAsync(userId);
        await AddAsync(userId);
        await AddAsync(otherUserId);

        Assert.Equal(HttpStatusCode.NoContent, (await ReadAllAsync(client)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await ReadAllAsync(client)).StatusCode);

        Assert.Equal(0, await UnreadCountAsync(client));
        Assert.Equal(1, await UnreadCountAsync(otherClient));
    }
}
