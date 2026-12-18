namespace Market.Application.Modules.Settings.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommand : IRequest<Unit>
{
    public int ExpiryWarningDays { get; set; }
    public int DefaultMinStockLevel { get; set; }
}
