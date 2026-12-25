namespace Market.Application.Modules.Notifications.Commands.MarkAllAsRead;

public sealed class MarkAllNotificationsAsReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkAllNotificationsAsReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken ct)
    {
        // Petlja umjesto ExecuteUpdateAsync, jer njega InMemory baza iz testova ne podržava
        var unread = await ctx.Notifications
            .Where(x => x.UserId == currentUser.UserId && !x.IsRead)
            .ToListAsync(ct);

        foreach (var notification in unread)
            notification.IsRead = true;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
