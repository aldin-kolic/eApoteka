namespace Market.Application.Modules.Users.Commands.Enable;

public sealed class EnableUserCommandHandler(IAppDbContext ctx)
    : IRequestHandler<EnableUserCommand, Unit>
{
    public async Task<Unit> Handle(EnableUserCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Korisnik (ID={request.Id}) nije pronađen.");

        // Bez provjere "sam sebi": onemogucen admin ne moze poslati zahtjev (401).
        // Bez odjave: onemogucen korisnik nema aktivnih sesija (obrisane pri Disable).
        // Idempotentno: vec omogucen korisnik ostaje omogucen, bez greske.
        user.IsEnabled = true;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
