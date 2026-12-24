using Market.Domain.Entities.Medicines;

namespace Market.Application.Modules.Medicines.Commands.Create;

public sealed class CreateMedicineCommandHandler(IAppDbContext db)
    : IRequestHandler<CreateMedicineCommand, int>
{
    public async Task<int> Handle(CreateMedicineCommand request, CancellationToken ct)
    {
        var medicineName = request.Name.Trim();
        var medicineForm = request.Form.Trim();
        var medicineManufacturer = request.Manufacturer.Trim();

        if (await db.Medicines.AnyAsync(x => x.Name.ToLower() == medicineName.ToLower()
                                            && x.Form.ToLower() == medicineForm.ToLower()
                                            && x.Manufacturer.ToLower() == medicineManufacturer.ToLower(), ct))
        {
            throw new MarketConflictException("Lijek sa ovim nazivom, oblikom i proizvođačem već postoji.");
        }

        var medicine = new MedicineEntity
        {
            Name = medicineName,
            AtcCode = request.AtcCode.Trim().ToUpperInvariant(),
            Form = medicineForm,
            Manufacturer = medicineManufacturer,
            IsOnList = request.IsOnList,
            PackageSize = request.PackageSize,
            UnitsPerPiece = request.UnitsPerPiece,
            Price = request.Price,
            ParticipationAmount = request.ParticipationAmount,
            MinStockLevel = request.MinStockLevel,
        };
        db.Medicines.Add(medicine);
        await db.SaveChangesAsync(ct);

        return medicine.Id;
    }
}