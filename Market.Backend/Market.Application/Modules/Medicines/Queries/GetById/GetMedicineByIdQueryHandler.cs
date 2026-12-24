namespace Market.Application.Modules.Medicines.Queries.GetById;

public sealed class GetMedicineByIdQueryHandler(IAppDbContext ctx) : IRequestHandler<GetMedicineByIdQuery, GetMedicineByIdQueryDto>
{
    public async Task<GetMedicineByIdQueryDto> Handle(GetMedicineByIdQuery request, CancellationToken cancellationToken)
    {
        var q = ctx.Medicines.AsNoTracking();

        var medicine = await q
            .Where(x => x.Id == request.Id)
            .Select(x => new GetMedicineByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                AtcCode = x.AtcCode,
                Form = x.Form,
                Manufacturer = x.Manufacturer,
                IsOnList = x.IsOnList,
                PackageSize = x.PackageSize,
                UnitsPerPiece = x.UnitsPerPiece,
                Price = x.Price,
                ParticipationAmount = x.ParticipationAmount,
                MinStockLevel = x.MinStockLevel,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (medicine == null) 
            throw new MarketNotFoundException($"Lijek sa Id-om {request.Id} ne postoji.");

        return medicine;
    }
}
