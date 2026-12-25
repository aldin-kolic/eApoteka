namespace Market.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed class MarkNotificationAsReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkNotificationAsReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationAsReadCommand request, CancellationToken ct)
    {
        // Tuđa obavijest se ponaša kao nepostojeća (404), da se ne otkrije da postoji
        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == currentUser.UserId, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Obavijest sa Id-om {request.Id} ne postoji.");

        // Već pročitana nije greška: EF ne vidi promjenu, pa ništa i ne upisuje
        notification.IsRead = true;
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
