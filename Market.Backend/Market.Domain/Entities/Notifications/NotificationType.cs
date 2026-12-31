using System.Text.Json.Serialization;

namespace Market.Domain.Entities.Notifications;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum NotificationType
{
    TherapyRequestApproved = 1,
    TherapyRequestRejected = 2,
    TherapyPrescribed = 3,
    LowStock = 4,
    BatchExpiring = 5
}
