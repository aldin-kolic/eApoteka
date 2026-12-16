namespace Market.Application.Modules.Users.Queries.GetById;

public sealed class GetUserByIdQueryHandler(IAppDbContext ctx) : IRequestHandler<GetUserByIdQuery, GetUserByIdQueryDto>
{
    public async Task<GetUserByIdQueryDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Users.AsNoTracking();

        var user = await q
            .Where(x => x.Id == request.Id)
            .Select(x => new GetUserByIdQueryDto
            {
                Id = x.Id,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Email = x.Email,
                City = x.City,
                Address = x.Address,
                Role = x.GetRole(),
                IsEnabled = x.IsEnabled,
                CreatedAtUtc = x.CreatedAtUtc,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null) 
            throw new MarketNotFoundException($"Korisnik sa Id-om {request.Id} ne postoji.");

        return user;
    }
}
