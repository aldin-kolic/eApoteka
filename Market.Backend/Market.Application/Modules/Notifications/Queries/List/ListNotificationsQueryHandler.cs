namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        var q = ctx.Notifications
            .AsNoTracking()
            .Where(x => x.UserId == currentUser.UserId);

        if (request.UnreadOnly)
            q = q.Where(x => !x.IsRead);

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListNotificationsQueryDto
            {
                Id = x.Id,
                Type = x.Type,
                Subject = x.Subject,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
