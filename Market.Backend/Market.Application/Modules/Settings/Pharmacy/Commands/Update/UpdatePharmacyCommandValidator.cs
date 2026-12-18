using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Pharmacy.Commands.Update;

public sealed class UpdatePharmacyCommandValidator : AbstractValidator<UpdatePharmacyCommand>
{
    public UpdatePharmacyCommandValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Naziv apoteke je obavezan.")
            .MaximumLength(PharmacyEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati maksimalno {PharmacyEntity.Constraints.NameMaxLength} karaktera.");

        RuleFor(x => x.Address)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Adresa je obavezna.")
            .MaximumLength(PharmacyEntity.Constraints.AddressMaxLength)
            .WithMessage($"Adresa može imati maksimalno {PharmacyEntity.Constraints.AddressMaxLength} karaktera.");

        RuleFor(x => x.City)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Grad je obavezan.")
            .MaximumLength(PharmacyEntity.Constraints.CityMaxLength)
            .WithMessage($"Grad može imati maksimalno {PharmacyEntity.Constraints.CityMaxLength} karaktera.");

        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Telefon je obavezan.")
            .MaximumLength(PharmacyEntity.Constraints.PhoneMaxLength)
            .WithMessage($"Telefon može imati maksimalno {PharmacyEntity.Constraints.PhoneMaxLength} karaktera.")
            .Matches(@"^[0-9+\-/() ]+$")
            .WithMessage("Telefon smije sadržavati samo cifre, razmak i znakove + - / ( ).");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Email je obavezan.")
            .EmailAddress()
            .WithMessage("Email nije ispravan.")
            .MaximumLength(PharmacyEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati maksimalno {PharmacyEntity.Constraints.EmailMaxLength} karaktera.");

        // Opciono polje: null prolazi, provjerava se samo dužina.
        RuleFor(x => x.WorkingHours)
            .MaximumLength(PharmacyEntity.Constraints.WorkingHoursMaxLength)
            .WithMessage($"Radno vrijeme može imati maksimalno {PharmacyEntity.Constraints.WorkingHoursMaxLength} karaktera.");
    }
}
