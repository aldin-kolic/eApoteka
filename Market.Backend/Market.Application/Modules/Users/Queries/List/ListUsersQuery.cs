namespace Market.Application.Modules.Users.Queries.List;

public sealed class ListUsersQuery : BasePagedQuery<ListUsersQueryDto>
{
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
    public UserRole? Role { get; init; }
    public bool? IsEnabled { get; init; }
}