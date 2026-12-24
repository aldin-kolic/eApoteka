namespace Market.Application.Modules.Medicines.Commands.Update;

public sealed class UpdateMedicineCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateMedicineCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMedicineCommand request, CancellationToken ct)
    {
        var medicine = await ctx.Medicines
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (medicine is null)
            throw new MarketNotFoundException($"Lijek (ID={request.Id}) nije pronađen.");

        var medicineName = request.Name.Trim();
        var medicineForm = request.Form.Trim();
        var medicineManufacturer = request.Manufacturer.Trim();

        if (await ctx.Medicines.AnyAsync(x => x.Name.ToLower() == medicineName.ToLower()
                                            && x.Form.ToLower() == medicineForm.ToLower()
                                            && x.Manufacturer.ToLower() == medicineManufacturer.ToLower() 
                                            && x.Id != request.Id, ct))
        {
            throw new MarketConflictException("Lijek sa ovim nazivom, oblikom i proizvođačem već postoji.");
        }

        medicine.Name = medicineName;
        medicine.AtcCode = request.AtcCode.Trim().ToUpperInvariant();
        medicine.Form = medicineForm;
        medicine.Manufacturer = medicineManufacturer;
        medicine.IsOnList = request.IsOnList;
        medicine.PackageSize = request.PackageSize;
        medicine.UnitsPerPiece = request.UnitsPerPiece;
        medicine.Price = request.Price;
        medicine.ParticipationAmount = request.ParticipationAmount;
        medicine.MinStockLevel = request.MinStockLevel;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
