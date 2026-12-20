using Market.Domain.Entities.Patients;

namespace Market.Application.Modules.Patients.Commands.Update;

public sealed class UpdatePatientCommandValidator : AbstractValidator<UpdatePatientCommand>
{
    public UpdatePatientCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Ime je obavezno.")
            .MaximumLength(PatientEntity.Constraints.FirstNameMaxLength)
            .WithMessage($"Ime može imati maksimalno {PatientEntity.Constraints.FirstNameMaxLength} karaktera.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Prezime je obavezno.")
            .MaximumLength(PatientEntity.Constraints.LastNameMaxLength)
            .WithMessage($"Prezime može imati maksimalno {PatientEntity.Constraints.LastNameMaxLength} karaktera.");
            
        RuleFor(x => x.Address)
            .MaximumLength(PatientEntity.Constraints.AddressMaxLength)
            .WithMessage($"Adresa može imati maksimalno {PatientEntity.Constraints.AddressMaxLength} karaktera.");

        RuleFor(x => x.City)
            .MaximumLength(PatientEntity.Constraints.CityMaxLength)
            .WithMessage($"Grad može imati maksimalno {PatientEntity.Constraints.CityMaxLength} karaktera.");

        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(PatientEntity.Constraints.PhoneMaxLength)
            .WithMessage($"Telefon može imati maksimalno {PatientEntity.Constraints.PhoneMaxLength} karaktera.")
            .Matches(@"^[0-9+\-/() ]+$")
            .WithMessage("Telefon smije sadržavati samo cifre, razmak i znakove + - / ( ).")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Jmbg)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("JMBG je obavezan.")
            .Must(Jmbg.IsValid)
            .WithMessage("JMBG nije ispravan.");
        
        RuleFor(x => x.DateOfBirth)
            .Must((cmd, dateOfBirth) => 
                Jmbg.TryGetDateOfBirth(cmd.Jmbg, out var dateFromJmbg)
                && dateFromJmbg == dateOfBirth)
            .When(x => Jmbg.IsValid(x.Jmbg))
            .WithMessage("Datum rođenja ne odgovara JMBG-u.");
    }
}