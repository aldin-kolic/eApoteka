using System.Text.Json.Serialization;

namespace Market.Domain.Entities.Dispensings;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DispensingStatus
{
    Completed = 1,
    Cancelled = 2
}
