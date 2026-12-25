using Market.Application.Modules.Notifications.Commands.MarkAllAsRead;
using Market.Application.Modules.Notifications.Commands.MarkAsRead;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;

namespace Market.API.Controllers;

/// <summary>
/// Obavijesti prijavljenog korisnika, bilo koje uloge. Svako vidi i mijenja samo svoje (UserId iz tokena).
/// </summary>
[ApiController]
[Route("Notifications")]
[Authorize]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListNotificationsQueryDto>> List([FromQuery] ListNotificationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("unread-count")]
    public async Task<GetUnreadNotificationsCountQueryDto> GetUnreadCount(CancellationToken ct)
    {
        return await sender.Send(new GetUnreadNotificationsCountQuery(), ct);
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationAsReadCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
    {
        await sender.Send(new MarkAllNotificationsAsReadCommand(), ct);
        return NoContent();
    }
}
