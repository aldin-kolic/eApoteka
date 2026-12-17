namespace Market.Application.Modules.Users.Commands.Disable;

/// <summary>
/// Ukidanje pristupa aplikaciji (IsEnabled = false). Korisnik se ne brise, a odmah se odjavljuje sa svih uredjaja.
/// </summary>
public sealed class DisableUserCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
