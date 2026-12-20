namespace Market.Application.Modules.Patients.Queries.GetById;

public sealed class GetPatientByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser) 
    : IRequestHandler<GetPatientByIdQuery, GetPatientByIdQueryDto>
{
    public async Task<GetPatientByIdQueryDto> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Patients.AsNoTracking()
                .Where(x => x.Id == request.Id && x.DoctorId == currentUser.UserId);

        var patient = await q.Select(x => new GetPatientByIdQueryDto
            {
                Id = x.Id,
                Jmbg = x.Jmbg,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Phone = x.Phone,
                Address = x.Address,
                City = x.City,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (patient == null) 
            throw new MarketNotFoundException($"Pacijent sa Id-om {request.Id} ne postoji.");

        return patient;
    }
}
