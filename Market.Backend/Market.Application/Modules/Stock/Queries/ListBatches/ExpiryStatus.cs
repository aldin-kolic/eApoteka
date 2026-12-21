namespace Market.Application.Modules.Stock.Queries.ListBatches;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ExpiryStatus
{
    All,
    Expiring,
    Expired
}
