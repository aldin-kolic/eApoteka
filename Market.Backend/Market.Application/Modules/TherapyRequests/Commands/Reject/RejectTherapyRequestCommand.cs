namespace Market.Application.Modules.TherapyRequests.Commands.Reject;

public sealed class RejectTherapyRequestCommand : IRequest<Unit>
{
    // Id dolazi iz rute (postavlja ga kontroler), a Reason iz tijela zahtjeva
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
}
