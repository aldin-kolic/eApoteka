namespace Market.Application.Modules.Users.Commands.Update;

public sealed class UpdateUserCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public UserRole? Role { get; set; }
}
