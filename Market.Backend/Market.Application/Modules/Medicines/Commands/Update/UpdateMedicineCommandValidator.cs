using Market.Domain.Entities.Medicines;

namespace Market.Application.Modules.Medicines.Commands.Update;

public sealed class UpdateMedicineCommandValidator : AbstractValidator<UpdateMedicineCommand>
{
    public UpdateMedicineCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Ime je obavezno.")
            .MaximumLength(MedicineEntity.Constraints.NameMaxLength)
            .WithMessage($"Ime može imati maksimalno {MedicineEntity.Constraints.NameMaxLength} karaktera.");

        RuleFor(x => x.AtcCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ATC kod je obavezan.")
            .Length(MedicineEntity.Constraints.AtcCodeLength)
            .WithMessage($"ATC kod mora biti tačno {MedicineEntity.Constraints.AtcCodeLength} karaktera dug.");

        RuleFor(x => x.Form)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Oblik lijeka je obavezno polje.")
            .MaximumLength(MedicineEntity.Constraints.FormMaxLength)
            .WithMessage($"Oblik lijeka može biti maksimalno {MedicineEntity.Constraints.FormMaxLength} karaktera dug.");

        RuleFor(x => x.Manufacturer)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Ime proizvođača je obavezno.")
            .MaximumLength(MedicineEntity.Constraints.ManufacturerMaxLength)
            .WithMessage($"Proizvođač može biti maksimalno {MedicineEntity.Constraints.ManufacturerMaxLength} karaktera dug.");

        RuleFor(x => x.PackageSize)
            .GreaterThan(0)
            .WithMessage("Broj komada u pakovanju mora biti veći od 0.");

        // null je dozvoljen: lijek se dozira u komadima
        RuleFor(x => x.UnitsPerPiece)
            .GreaterThan(0)
            .WithMessage("Broj jedinica u komadu mora biti veći od 0.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Cijena mora biti veća od 0.");

        RuleFor(x => x.MinStockLevel)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimalna količina na stanju ne može biti negativna.");

        RuleFor(x => x.ParticipationAmount)
            .NotNull()
            .When(x => x.IsOnList)
            .WithMessage("Participacija mora imati vrijednost jer je na listi.");

        RuleFor(x => x.ParticipationAmount)
            .Null()
            .When(x => !x.IsOnList)
            .WithMessage("Lijek koji nije na listi ne može imati participaciju.");

        RuleFor(x => x.ParticipationAmount)
            .LessThanOrEqualTo(x => x.Price)
            .WithMessage("Participacija mora biti manja ili jednaka cijeni lijeka.");

        RuleFor(x => x.ParticipationAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Participacija ne može biti manja od 0.");
    }
}
