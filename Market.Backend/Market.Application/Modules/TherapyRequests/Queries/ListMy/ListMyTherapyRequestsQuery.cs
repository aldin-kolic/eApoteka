using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Queries.ListMy;

public sealed class ListMyTherapyRequestsQuery : BasePagedQuery<ListMyTherapyRequestsQueryDto>
{
    public TherapyRequestStatus? Status { get; init; }
}