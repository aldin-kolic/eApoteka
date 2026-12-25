namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQuery : BasePagedQuery<ListNotificationsQueryDto>
{
    public bool UnreadOnly { get; init; }
}
