using Market.Application.Modules.Auth.Common;

namespace Market.Application.Modules.Users.Commands.Disable;

public sealed class DisableUserCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<DisableUserCommand, Unit>
{
    public async Task<Unit> Handle(DisableUserCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Korisnik (ID={request.Id}) nije pronađen.");

        // Admin bi sebi zakljucao aplikaciju (a mozda je i jedini admin).
        if (user.Id == currentUser.UserId)
            throw new MarketConflictException("Ne možete ukinuti pristup sebi.");

        // Idempotentno: drugi klik (ili drugi admin) dobija uspjeh, a ne gresku.
        if (!user.IsEnabled)
            return Unit.Value;

        user.IsEnabled = false;

        // Login vec odbija IsEnabled = false; ovo odjavljuje i vec prijavljene uredjaje
        // (TokenVersion++ -> stari access token odmah 401, refresh tokeni obrisani).
        await ctx.RevokeAllSessionsAsync(user, timeProvider.GetUtcNow().UtcDateTime, ct);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
