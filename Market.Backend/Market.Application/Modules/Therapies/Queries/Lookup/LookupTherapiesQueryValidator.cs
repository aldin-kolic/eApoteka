using Market.Domain.Entities.Patients;

namespace Market.Application.Modules.Therapies.Queries.Lookup;

public sealed class LookupTherapiesQueryValidator : AbstractValidator<LookupTherapiesQuery>
{
    public LookupTherapiesQueryValidator()
    {
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Unesite JMBG ili skenirajte kod.")
            // Trim: neki skeneri iza koda dodaju razmak ili novi red
            .Must(code => Guid.TryParse(code.Trim(), out _) || Jmbg.IsValid(code.Trim()))
            .WithMessage("Kod mora biti ispravan JMBG ili QR kod terapije.");
    }
}
