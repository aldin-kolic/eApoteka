namespace Market.Application.Modules.TherapyRequests.Commands.Approve;

public sealed class ApproveTherapyRequestCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
