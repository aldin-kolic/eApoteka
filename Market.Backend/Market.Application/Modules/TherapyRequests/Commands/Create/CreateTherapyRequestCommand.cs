namespace Market.Application.Modules.TherapyRequests.Commands.Create;

public sealed class CreateTherapyRequestCommand : IRequest<int>
{
    public int MedicineId { get; set; }
    public string Note { get; set; } = string.Empty;
}