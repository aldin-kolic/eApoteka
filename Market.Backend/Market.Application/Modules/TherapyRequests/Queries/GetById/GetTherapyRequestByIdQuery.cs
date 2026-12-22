namespace Market.Application.Modules.TherapyRequests.Queries.GetById;

public sealed class GetTherapyRequestByIdQuery : IRequest<GetTherapyRequestByIdQueryDto>
{
    public int Id { get; init; }
}
