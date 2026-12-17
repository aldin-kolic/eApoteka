using Market.Application.Modules.Auth.Common;

namespace Market.Application.Modules.Users.Commands.Update;

public sealed class UpdateUserCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<UpdateUserCommand, Unit>
{
    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        // Obavezna polja, duzine i uloga (nije null) provjerava UpdateUserCommandValidator.
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Korisnik (ID={request.Id}) nije pronađen.");

        // Email smije ostati isti; zauzet je samo ako ga ima DRUGI korisnik.
        var email = request.Email.Trim().ToLowerInvariant();
        if (await ctx.Users.AnyAsync(u => u.Email.ToLower() == email && u.Id != user.Id, ct))
            throw new MarketConflictException("Email je već registrovan.");

        // Pravila za ulogu vaze samo kad se uloga MIJENJA
        // (inace admin ne bi mogao sebi ispraviti ni adresu).
        var newRole = request.Role!.Value;
        if (newRole != user.GetRole())
        {
            if (user.Id == currentUser.UserId)
                throw new MarketConflictException("Ne možete promijeniti svoju ulogu.");

            // Pacijent mora imati doktora (FK Restrict): prvo se pacijenti prebace drugom doktoru.
            if (user.IsDoctor && await ctx.Patients.AnyAsync(p => p.DoctorId == user.Id, ct))
                throw new MarketConflictException("Doktoru koji ima pacijente ne može se promijeniti uloga.");

            user.SetRole(newRole);

            // Uloge su u JWT-u: stari token bi imao staru ulogu, zato odjava sa svih uredjaja.
            await ctx.RevokeAllSessionsAsync(user, timeProvider.GetUtcNow().UtcDateTime, ct);
        }

        user.Firstname = request.Firstname.Trim();
        user.Lastname = request.Lastname.Trim();
        user.Email = email;
        user.Address = request.Address.TrimToNull();
        user.City = request.City.TrimToNull();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
