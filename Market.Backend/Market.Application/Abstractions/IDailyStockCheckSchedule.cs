namespace Market.Application.Abstractions;

/// <summary>Raspored dnevne provjere zaliha iz postavki aplikacije (sekcija "DailyStockCheck").</summary>
public interface IDailyStockCheckSchedule
{
    /// <summary>Isključuje se samo automatsko pokretanje; ručno radi uvijek.</summary>
    bool IsEnabled { get; }

    /// <summary>Null kad je dnevna provjera isključena.</summary>
    DateTime? GetNextRunAtUtc();
}
