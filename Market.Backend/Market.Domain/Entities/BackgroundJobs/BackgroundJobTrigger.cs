using System.Text.Json.Serialization;

namespace Market.Domain.Entities.BackgroundJobs;

/// <summary>Šta je pokrenulo proces: start aplikacije, dnevni termin ili administrator.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BackgroundJobTrigger
{
    Startup = 1,
    Scheduled = 2,
    Manual = 3
}
