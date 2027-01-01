using Market.Domain.Entities.Notifications;

namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryDto
{
    public required int Id { get; init; }
    public required NotificationType Type { get; init; }

    /// <summary>Naziv lijeka ili dijagnoza; tekst obavijesti sklapa frontend.</summary>
    public required string Subject { get; init; }

    /// <summary>Lijek na koji se odnosi obavijest o lageru; null kod obavijesti pacijentu.</summary>
    public required int? MedicineId { get; init; }

    /// <summary>Serija kojoj ističe rok; null kod ostalih vrsta.</summary>
    public required string? BatchNumber { get; init; }
    public required DateOnly? ExpiryDate { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
