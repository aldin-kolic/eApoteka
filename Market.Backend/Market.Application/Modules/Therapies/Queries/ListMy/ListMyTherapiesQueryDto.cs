namespace Market.Application.Modules.Therapies.Queries.ListMy;

public sealed class ListMyTherapiesQueryDto
{
    public required int Id { get; init; }
    public required string DiagnosisCode { get; init; }
    public required string Diagnosis { get; init; }
    public required string DoctorName { get; init; }
    public required DateOnly StartDate { get; init; }

    /// <summary>Zadnji dan terapije (računa se, nije kolona u bazi).</summary>
    public required DateOnly EndDate { get; init; }
    public required int DurationDays { get; init; }

    /// <summary>Danas je između početka i kraja terapije.</summary>
    public required bool IsActive { get; init; }

    /// <summary>Tekst koji frontend crta kao QR kod.</summary>
    public required Guid QrCode { get; init; }
    public required IReadOnlyList<ListMyTherapiesQueryItemDto> Items { get; init; }
}

public sealed class ListMyTherapiesQueryItemDto
{
    public required int Id { get; init; }
    public required int MedicineId { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string Dosage { get; init; }

    /// <summary>Doziranje je u jedinicama (inzulin), a ne u komadima.</summary>
    public required bool IsDosedInUnits { get; init; }
    public required int BoxesNeeded { get; init; }

    // Sljedeća tri polja se ne mogu izračunati u SQL-u, pa ih handler upisuje poslije upita (PickupStatusReader)

    /// <summary>Koliko kutija pacijent još može podići do kraja terapije (propušteni mjeseci propadaju).</summary>
    public int BoxesRemaining { get; set; }

    /// <summary>Koliko kutija može podići danas.</summary>
    public int BoxesAllowedNow { get; set; }

    /// <summary>Od kojeg dana može podići sljedeće kutije; null = nema više podizanja.</summary>
    public DateOnly? NextPickupDate { get; set; }
    public required int PackageSize { get; init; }
    public required string? Instructions { get; init; }
}
