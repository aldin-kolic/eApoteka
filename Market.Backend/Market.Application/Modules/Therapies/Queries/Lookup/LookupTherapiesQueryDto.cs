namespace Market.Application.Modules.Therapies.Queries.Lookup;

/// <summary>
/// Šta farmaceut vidi o pacijentu. JMBG, QR kod i dijagnoza namjerno nisu ovdje: za izdavanje nisu potrebni.
/// </summary>
public sealed class LookupTherapiesQueryDto
{
    public required LookupTherapiesQueryPatientDto Patient { get; init; }
    public required IReadOnlyList<LookupTherapiesQueryTherapyDto> Therapies { get; init; }
}

public sealed class LookupTherapiesQueryPatientDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateOnly DateOfBirth { get; init; }
}

public sealed class LookupTherapiesQueryTherapyDto
{
    public required int Id { get; init; }
    public required string DoctorName { get; init; }
    public required DateOnly StartDate { get; init; }

    /// <summary>Zadnji dan terapije (računa se, nije kolona u bazi).</summary>
    public required DateOnly EndDate { get; init; }
    public required int DurationDays { get; init; }

    /// <summary>Danas je između početka i kraja terapije.</summary>
    public required bool IsActive { get; init; }
    public required IReadOnlyList<LookupTherapiesQueryItemDto> Items { get; init; }
}

public sealed class LookupTherapiesQueryItemDto
{
    /// <summary>Id stavke terapije, šalje se pri izdavanju.</summary>
    public required int Id { get; init; }
    public required int MedicineId { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string Dosage { get; init; }

    /// <summary>Doziranje je u jedinicama (inzulin), a ne u komadima.</summary>
    public required bool IsDosedInUnits { get; init; }
    public required int BoxesNeeded { get; init; }

    /// <summary>Koliko kutija ima na lageru (bez isteklih serija).</summary>
    public required int AvailableQuantity { get; init; }

    /// <summary>Lijek s liste: plaća se participacija. Van liste: puna cijena.</summary>
    public required bool IsOnList { get; init; }

    /// <summary>Puna cijena jedne kutije, u KM.</summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>Koliko pacijent plaća po kutiji, u KM.</summary>
    public required decimal PatientPaysPerBox { get; init; }

    // Sljedeća tri polja se ne mogu izračunati u SQL-u, pa ih handler upisuje poslije upita (PickupStatusReader)

    /// <summary>Koliko kutija pacijent još može podići do kraja terapije (propušteni mjeseci propadaju).</summary>
    public int BoxesRemaining { get; set; }

    /// <summary>Koliko kutija se smije izdati danas.</summary>
    public int BoxesAllowedNow { get; set; }

    /// <summary>Od kojeg dana se mogu podići sljedeće kutije; null = nema više podizanja.</summary>
    public DateOnly? NextPickupDate { get; set; }
    public required int PackageSize { get; init; }
    public required string? Instructions { get; init; }
}
