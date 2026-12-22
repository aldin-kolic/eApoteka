using System.Text.Json.Serialization;

namespace Market.Domain.Entities.Therapies;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TherapyRequestStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}