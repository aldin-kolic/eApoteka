namespace Market.Application.Modules.Patients.Queries.GetById;

public sealed class GetPatientByIdQuery : IRequest<GetPatientByIdQueryDto>
{
    public int Id { get; init; }
}
