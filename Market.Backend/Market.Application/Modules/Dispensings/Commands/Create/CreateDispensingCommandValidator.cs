namespace Market.Application.Modules.Dispensings.Commands.Create;

public sealed class CreateDispensingCommandValidator : AbstractValidator<CreateDispensingCommand>
{
    public CreateDispensingCommandValidator()
    {
        // Sve što treba bazu (preostale kutije, lager, da li je lijek na listi...) provjerava handler

        RuleFor(x => x.PatientId)
            .GreaterThan(0)
            .WithMessage("Pacijent je obavezan.");

        RuleFor(x => x.TherapyItems)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(items => items.All(x => x is not null))
            .WithMessage("Stavka izdavanja ne može biti prazna.")
            .Must(items => items.Select(x => x.TherapyItemId).Distinct().Count() == items.Count)
            .WithMessage("Isti lijek je dodan više puta.");

        RuleFor(x => x.OffListItems)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(items => items.All(x => x is not null))
            .WithMessage("Stavka izdavanja ne može biti prazna.")
            .Must(items => items.Select(x => x.MedicineId).Distinct().Count() == items.Count)
            .WithMessage("Isti lijek je dodan više puta.");

        RuleFor(x => x)
            .Must(x => x.TherapyItems is not { Count: 0 } || x.OffListItems is not { Count: 0 })
            .WithName("Items")
            .WithMessage("Odaberite bar jedan lijek za izdavanje.");

        RuleFor(x => x.TherapyId)
            .Must((command, therapyId) => therapyId.HasValue == command.TherapyItems is { Count: > 0 })
            .WithMessage("Terapija se šalje samo uz lijekove iz terapije.");

        RuleFor(x => x.ExpectedToPay)
            .NotNull()
            .WithMessage("Iznos za plaćanje je obavezan.")
            .GreaterThanOrEqualTo(0)
            .WithMessage("Iznos za plaćanje ne može biti negativan.");

        RuleFor(x => x.PaymentCurrency)
            .Must(PaymentCurrencies.IsAllowed)
            .WithMessage("Plaća se samo u KM ili EUR.");

        RuleFor(x => x.ExpectedPaymentAmount)
            .NotNull()
            .When(x => PaymentCurrencies.Normalize(x.PaymentCurrency) != PaymentCurrencies.Bam)
            .WithMessage("Iznos u izabranoj valuti je obavezan.")
            .GreaterThanOrEqualTo(0)
            .WithMessage("Iznos u izabranoj valuti ne može biti negativan.");

        RuleForEach(x => x.TherapyItems)
            .Where(x => x is not null)
            .ChildRules(item =>
            {
                item.RuleFor(x => x.TherapyItemId)
                    .GreaterThan(0)
                    .WithMessage("Stavka terapije je obavezna.");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Broj kutija mora biti veći od 0.");
            });

        RuleForEach(x => x.OffListItems)
            .Where(x => x is not null)
            .ChildRules(item =>
            {
                item.RuleFor(x => x.MedicineId)
                    .GreaterThan(0)
                    .WithMessage("Lijek je obavezan.");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Broj kutija mora biti veći od 0.");

                item.RuleFor(x => x.PrescriptionConfirmed)
                    .Equal(true)
                    .WithMessage("Lijek van liste se izdaje samo uz recept.");
            });
    }
}
