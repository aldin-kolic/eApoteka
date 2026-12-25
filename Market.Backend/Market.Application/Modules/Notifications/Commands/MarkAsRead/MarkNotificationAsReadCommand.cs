namespace Market.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed class MarkNotificationAsReadCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
