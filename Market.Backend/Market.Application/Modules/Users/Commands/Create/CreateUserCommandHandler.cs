namespace Market.Application.Modules.Users.Commands.Create;

public sealed class CreateUserCommandHandler(
    IAppDbContext ctx,
    IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<CreateUserCommand, int>
{
    public async Task<int> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await ctx.Users.AnyAsync(u => u.Email.ToLower() == email, ct))
            throw new MarketConflictException("Email je već registrovan.");

        var user = new MarketUserEntity
        {
            Firstname = request.Firstname.Trim(),
            Lastname = request.Lastname.Trim(),
            Email = email,
            Address = request.Address.TrimToNull(),
            City = request.City.TrimToNull(),
            IsEnabled = true,
        };
        user.SetRole(request.Role);
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        ctx.Users.Add(user);

        await ctx.SaveChangesAsync(ct);

        return user.Id;
    }
}