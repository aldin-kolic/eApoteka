using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Queries.GetById;

public sealed class GetTherapyRequestByIdQueryDto
{
    public required int Id { get; init; }
    public required int PatientId { get; init; }
    public required string PatientName { get; init; }
    public required DateOnly PatientDateOfBirth { get; init; }
    public required int MedicineId { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required int? MedicineUnitsPerPiece { get; init; }
    public required string Note { get; init; }
    public required TherapyRequestStatus Status { get; init; }
    public required string? DoctorComment { get; init; }
    public required DateTime CreatedAtUtc { get; init; }

    /// <summary>Terapija propisana iz ovog zahtjeva; null = još nije propisana.</summary>
    public required int? TherapyId { get; init; }
}
