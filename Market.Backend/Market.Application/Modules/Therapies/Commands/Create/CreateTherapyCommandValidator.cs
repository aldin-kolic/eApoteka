using System.ComponentModel;
using System.Text.RegularExpressions;
using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.Therapies.Commands.Create;

public sealed class CreateTherapyCommandValidator : AbstractValidator<CreateTherapyCommand>
{
    public CreateTherapyCommandValidator(TimeProvider timeProvider)
    {
        // Sve što treba bazu (čiji je pacijent, da li lijek postoji...) provjerava handler

        // 1) PatientId: veći od 0, "Pacijent je obavezan."
        RuleFor(x => x.PatientId)
            .GreaterThan(0)
            .WithMessage("Pacijent je obavezan.");

        RuleFor(x => x.DiagnosisCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Šifra dijagnoze je obavezna.")
            .Must(code => Regex.IsMatch(code.Trim(), @"^[A-Za-z][0-9]{2}(\.[0-9]{1,2})?$"))
            .WithMessage("Šifra dijagnoze mora biti u MKB-10 formatu (npr. I10, E11.9).");

        RuleFor(x => x.Diagnosis)
            .NotEmpty()
            .WithMessage("Opis dijagnoze je obavezan.")
            .MaximumLength(TherapyEntity.Constraints.DiagnosisMaxLength)
            .WithMessage($"Opis dijagnoze može imati maksimalno {TherapyEntity.Constraints.DiagnosisMaxLength} karaktera.");

        // 2) StartDate: obavezan, i ne prije današnjeg dana
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Datum početka je obavezan.")
            .GreaterThanOrEqualTo(_ => DateOnly.FromDateTime(timeProvider.GetLocalNow().Date))
            .WithMessage("Datum početka ne može biti u prošlosti.");
        // 3) DurationDays: između MinDurationDays i MaxDurationDays
        RuleFor(x => x.DurationDays)
            .InclusiveBetween(TherapyEntity.Constraints.MinDurationDays, TherapyEntity.Constraints.MaxDurationDays)
            .WithMessage($"Trajanje terapije mora biti između {TherapyEntity.Constraints.MinDurationDays} i {TherapyEntity.Constraints.MaxDurationDays} dana.");

        RuleFor(x => x.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Dodajte bar jedan lijek.")
            .Must(items => items.Count <= TherapyEntity.Constraints.MaxItems)
            .WithMessage($"Terapija može imati najviše {TherapyEntity.Constraints.MaxItems} lijekova.")
            .Must(items => items.Select(l => l.MedicineId).Distinct().Count() == items.Count())
            .WithMessage("Isti lijek je dodan više puta.");

        RuleForEach(x => x.Items).ChildRules(line =>
        {
            line.RuleFor(l => l.MedicineId)
                .GreaterThan(0)
                .WithMessage("Lijek je obavezan.");

            line.RuleFor(l => l.Dosage)
                .Must(code => Dosage.IsValid(code))
                .WithMessage("Doziranje mora biti u formatu ujutro-podne-naveče (npr. 1-0-1), s bar jednom tabletom.");
            
            line.RuleFor(l => l.Instructions)
                .MaximumLength(TherapyItemEntity.Constraints.InstructionsMaxLength)
                .WithMessage($"Napomena može imati maksimalno {TherapyItemEntity.Constraints.InstructionsMaxLength} karaktera.");
        });
    }
}
