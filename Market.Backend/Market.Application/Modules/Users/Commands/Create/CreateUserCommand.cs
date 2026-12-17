namespace Market.Application.Modules.Users.Commands.Create;

public sealed class CreateUserCommand : IRequest<int>
{
    public string Firstname { get; init; } = string.Empty;

    public string Lastname { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string? Address { get; init; }

    public string? City { get; init; }
    public UserRole Role { get; init; } = UserRole.Patient;
}
