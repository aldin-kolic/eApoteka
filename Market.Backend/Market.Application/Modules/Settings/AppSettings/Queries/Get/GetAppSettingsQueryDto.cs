namespace Market.Application.Modules.Settings.AppSettings.Queries.Get;

public sealed class GetAppSettingsQueryDto
{
    public required int ExpiryWarningDays { get; init; }
    public required int DefaultMinStockLevel { get; init; }
}
