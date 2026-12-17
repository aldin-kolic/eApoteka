namespace Market.Application.Modules.Users.Commands.Enable;

/// <summary>
/// Vracanje pristupa aplikaciji (IsEnabled = true). Korisnik se prijavljuje svojom postojecom lozinkom.
/// </summary>
public sealed class EnableUserCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
