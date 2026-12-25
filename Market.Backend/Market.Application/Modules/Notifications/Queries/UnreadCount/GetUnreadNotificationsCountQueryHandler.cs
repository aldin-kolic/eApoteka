namespace Market.Application.Modules.Notifications.Queries.UnreadCount;

public sealed class GetUnreadNotificationsCountQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetUnreadNotificationsCountQuery, GetUnreadNotificationsCountQueryDto>
{
    public async Task<GetUnreadNotificationsCountQueryDto> Handle(GetUnreadNotificationsCountQuery request, CancellationToken ct)
    {
        var count = await ctx.Notifications
            .CountAsync(x => x.UserId == currentUser.UserId && !x.IsRead, ct);

        return new GetUnreadNotificationsCountQueryDto { Count = count };
    }
}
