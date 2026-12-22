using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Commands.Approve;

public sealed class ApproveTherapyRequestCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ApproveTherapyRequestCommand, Unit>
{
    public async Task<Unit> Handle(ApproveTherapyRequestCommand request, CancellationToken ct)
    {
        // 1) nadji zahtjev: po Id-u I da je poslan ovom doktoru
        var therapyRequest = await ctx.TherapyRequests
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.DoctorId == currentUser.UserId, ct);

        // 2) nema ga -> 404
        if (therapyRequest == null)
            throw new MarketNotFoundException($"Zahtjev sa Id-om {request.Id} ne postoji.");

        // 3) nije na cekanju -> 409
        if (therapyRequest.Status != TherapyRequestStatus.Pending)
            throw new MarketConflictException("Zahtjev je već obrađen.");

        // 4) promijeni status i snimi
        therapyRequest.Status = TherapyRequestStatus.Approved;
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
