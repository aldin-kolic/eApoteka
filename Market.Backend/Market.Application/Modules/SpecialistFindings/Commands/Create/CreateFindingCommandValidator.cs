using System.Text.RegularExpressions;
using Market.Domain.Entities.Patients;

namespace Market.Application.Modules.SpecialistFindings.Commands.Create;

public sealed class CreateFindingCommandValidator : AbstractValidator<CreateFindingCommand>
{
    public CreateFindingCommandValidator()
    {
        // "Ne prije rodjenja pacijenta" treba bazu -> provjera je u handleru
        RuleFor(x => x.FindingDate)
            .NotEmpty()
            .WithMessage("Datum nalaza je obavezan.")
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Datum nalaza ne može biti u budućnosti.");

        RuleFor(x => x.SpecialistName)
            .NotEmpty()
            .WithMessage("Ime specijaliste je obavezno.")
            .MaximumLength(SpecialistFindingEntity.Constraints.SpecialistNameMaxLength)
            .WithMessage($"Ime specijaliste može imati maksimalno {SpecialistFindingEntity.Constraints.SpecialistNameMaxLength} karaktera.");

        RuleFor(x => x.Specialty)
            .NotEmpty()
            .WithMessage("Oblast je obavezna.")
            .MaximumLength(SpecialistFindingEntity.Constraints.SpecialtyMaxLength)
            .WithMessage($"Oblast može imati maksimalno {SpecialistFindingEntity.Constraints.SpecialtyMaxLength} karaktera.");

        // MKB-10: slovo + 2 cifre, opciono tacka + 1-2 cifre (I10, E11.9, J45.0).
        // Format se provjerava na sifri bez razmaka sa strane (handler je ionako Trim-a),
        // da " i10 " (npr. kopirano) ne padne. Regex vec ogranicava duzinu na max 6.
        RuleFor(x => x.DiagnosisCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Šifra dijagnoze je obavezna.")
            .Must(code => Regex.IsMatch(code.Trim(), @"^[A-Za-z][0-9]{2}(\.[0-9]{1,2})?$"))
            .WithMessage("Šifra dijagnoze mora biti u MKB-10 formatu (npr. I10, E11.9).");

        RuleFor(x => x.Diagnosis)
            .NotEmpty()
            .WithMessage("Opis dijagnoze je obavezan.")
            .MaximumLength(SpecialistFindingEntity.Constraints.DiagnosisMaxLength)
            .WithMessage($"Opis dijagnoze može imati maksimalno {SpecialistFindingEntity.Constraints.DiagnosisMaxLength} karaktera.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Nalaz i preporuka su obavezni.")
            .MaximumLength(SpecialistFindingEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Nalaz i preporuka mogu imati maksimalno {SpecialistFindingEntity.Constraints.DescriptionMaxLength} karaktera.");
    }
}
