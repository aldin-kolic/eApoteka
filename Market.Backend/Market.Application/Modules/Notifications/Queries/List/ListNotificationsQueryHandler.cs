namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        // IgnoreQueryFilters: obavijest mora pokazati seriju i kad je ona poslije obrisana
        var q = ctx.Notifications
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.UserId == currentUser.UserId);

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
                MedicineId = x.MedicineId,
                BatchNumber = x.StockBatch == null ? null : x.StockBatch.BatchNumber,
                ExpiryDate = x.StockBatch == null ? null : x.StockBatch.ExpiryDate,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
