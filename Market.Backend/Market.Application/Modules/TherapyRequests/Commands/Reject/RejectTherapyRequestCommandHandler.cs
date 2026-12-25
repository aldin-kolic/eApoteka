using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Commands.Reject;

public sealed class RejectTherapyRequestCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<RejectTherapyRequestCommand, Unit>
{
    public async Task<Unit> Handle(RejectTherapyRequestCommand request, CancellationToken ct)
    {
        // Tuđi zahtjev se ponaša kao nepostojeći (404)
        var therapyRequest = await ctx.TherapyRequests
            .Include(x => x.Patient)
            .Include(x => x.Medicine)
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.DoctorId == currentUser.UserId, ct);

        if (therapyRequest == null)
            throw new MarketNotFoundException($"Zahtjev sa Id-om {request.Id} ne postoji.");

        if (therapyRequest.Status != TherapyRequestStatus.Pending)
            throw new MarketConflictException("Zahtjev je već obrađen.");

        therapyRequest.Status = TherapyRequestStatus.Rejected;
        therapyRequest.DoctorComment = request.Reason.Trim();

        // Pacijent bez naloga nema kome stići obavijest
        if (therapyRequest.Patient.UserId is not null)
        {
            ctx.Notifications.Add(new NotificationEntity
            {
                UserId = therapyRequest.Patient.UserId.Value,
                Type = NotificationType.TherapyRequestRejected,
                Subject = therapyRequest.Medicine.Name
            });
        }

        // Status i obavijest idu u istoj transakciji: snimi se oboje ili ništa
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
