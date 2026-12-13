namespace Market.Application.Modules.Medicines.Commands.Delete;

public sealed class DeleteMedicineCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
