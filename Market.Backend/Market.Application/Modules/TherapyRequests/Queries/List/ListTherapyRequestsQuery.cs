using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Queries.List;

public sealed class ListTherapyRequestsQuery : BasePagedQuery<ListTherapyRequestsQueryDto>
{
    public TherapyRequestStatus? Status { get; init; }
}
