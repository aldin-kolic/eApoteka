using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Queries.List;

public sealed class ListTherapyRequestsQueryDto
{
    public required int Id { get; init; }
    public required int PatientId { get; init; }
    public required string PatientName { get; init; }
    public required string MedicineName { get; init; }
    public required string MedicineForm { get; init; }
    public required string Note { get; init; }
    public required TherapyRequestStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
