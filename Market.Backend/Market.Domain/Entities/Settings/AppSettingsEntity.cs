using Market.Domain.Common;

namespace Market.Domain.Entities.Settings;

public sealed class AppSettingsEntity : BaseEntity
{
    public int ExpiryWarningDays { get; set; }
    public int DefaultMinStockLevel { get; set; }
}