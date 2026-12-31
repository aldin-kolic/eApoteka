using System.Text.Json.Serialization;

namespace Market.Domain.Entities.BackgroundJobs;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BackgroundJobStatus
{
    Running = 1,
    Succeeded = 2,
    Failed = 3
}
