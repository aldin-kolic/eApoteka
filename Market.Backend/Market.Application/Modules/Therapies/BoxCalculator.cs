using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.Therapies;

/// <summary>
/// Broj kutija lijeka za cijelu terapiju. Izdaju se samo cijele kutije, pa se uvijek zaokružuje naviše.
/// </summary>
public static class BoxCalculator
{
    /// <param name="dosage">"ujutro-podne-naveče", u komadima ili jedinicama.</param>
    /// <param name="durationDays">Trajanje terapije u danima.</param>
    /// <param name="packageSize">Broj komada (tableta, penova) u kutiji.</param>
    /// <param name="unitsPerPiece">Broj jedinica u jednom komadu; null = dozira se u komadima.</param>
    public static int Calculate(string dosage, int durationDays, int packageSize, int? unitsPerPiece = null)
    {
        if (!Dosage.IsValid(dosage, inUnits: unitsPerPiece.HasValue))
            throw new ArgumentException($"Neispravno doziranje: '{dosage}'.", nameof(dosage));

        if (durationDays is < TherapyEntity.Constraints.MinDurationDays or > TherapyEntity.Constraints.MaxDurationDays)
            throw new ArgumentOutOfRangeException(nameof(durationDays));

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packageSize);
        if (unitsPerPiece.HasValue)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitsPerPiece.Value, nameof(unitsPerPiece));

        var totalDose = Dosage.DailyDose(dosage) * durationDays;

        // Inzulin: jedinice -> penovi. Tablete: doza je već broj komada.
        var pieces = unitsPerPiece.HasValue ? DivideRoundUp(totalDose, unitsPerPiece.Value) : totalDose;

        return DivideRoundUp(pieces, packageSize);
    }

    private static int DivideRoundUp(int value, int divisor) => value / divisor + (value % divisor > 0 ? 1 : 0);
}
