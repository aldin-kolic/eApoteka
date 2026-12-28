namespace Market.Application.Modules.Therapies.Queries.GetPdf;

/// <summary>Sve što piše u PDF-u terapije. JMBG namjerno nije ovdje: PDF se lako proslijedi dalje.</summary>
public sealed class TherapyPdfData
{
    public required TherapyPdfPharmacy Pharmacy { get; init; }
    public required TherapyPdfTherapy Therapy { get; init; }
}

public sealed class TherapyPdfPharmacy
{
    public required string Name { get; init; }
    public required string Address { get; init; }
    public required string City { get; init; }
    public required string Phone { get; init; }
    public required string Email { get; init; }
}

public sealed class TherapyPdfTherapy
{
    public required int Id { get; init; }
    public required string PatientName { get; init; }
    public required DateOnly PatientDateOfBirth { get; init; }
    public required string DoctorName { get; init; }
    public required string DiagnosisCode { get; init; }
    public required string Diagnosis { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
    public required int DurationDays { get; init; }
    public required IReadOnlyList<TherapyPdfItem> Items { get; init; }
}

public sealed class TherapyPdfItem
{
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string Dosage { get; init; }

    /// <summary>Doziranje je u jedinicama (inzulin), a ne u komadima.</summary>
    public required bool IsDosedInUnits { get; init; }
    public required int BoxesNeeded { get; init; }
    public required string? Instructions { get; init; }
}
