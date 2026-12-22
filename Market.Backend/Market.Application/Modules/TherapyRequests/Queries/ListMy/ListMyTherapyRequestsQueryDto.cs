using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Queries.ListMy;

public sealed class ListMyTherapyRequestsQueryDto
{
    public required int Id { get; init; }
    public required int MedicineId { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string Note { get; init; }
    public required TherapyRequestStatus Status { get; init; }
    public required string? DoctorComment { get; init; }
    public required string DoctorName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}