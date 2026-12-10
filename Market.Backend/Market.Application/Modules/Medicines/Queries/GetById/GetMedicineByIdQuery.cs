namespace Market.Application.Modules.Medicines.Queries.GetById;

public sealed class GetMedicineByIdQuery : IRequest<GetMedicineByIdQueryDto>
{
    public int Id { get; init; }
}
