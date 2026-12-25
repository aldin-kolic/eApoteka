using Market.Domain.Entities.Notifications;

namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryDto
{
    public required int Id { get; init; }
    public required NotificationType Type { get; init; }

    /// <summary>Naziv lijeka ili dijagnoza; tekst obavijesti sklapa frontend.</summary>
    public required string Subject { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
