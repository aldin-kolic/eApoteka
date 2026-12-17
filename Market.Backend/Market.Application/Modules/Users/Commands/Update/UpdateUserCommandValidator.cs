namespace Market.Application.Modules.Users.Commands.Update;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Firstname)
            .NotEmpty().WithMessage("Ime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.FirstnameMaxLength)
            .WithMessage($"Ime može imati najviše {MarketUserEntity.Constraints.FirstnameMaxLength} znakova.");

        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("Prezime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.LastnameMaxLength)
            .WithMessage($"Prezime može imati najviše {MarketUserEntity.Constraints.LastnameMaxLength} znakova.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email je obavezan.")
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati najviše {MarketUserEntity.Constraints.EmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.");

        RuleFor(x => x.Address)
            .MaximumLength(MarketUserEntity.Constraints.AddressMaxLength)
            .WithMessage($"Adresa može imati najviše {MarketUserEntity.Constraints.AddressMaxLength} znakova.");

        RuleFor(x => x.City)
            .MaximumLength(MarketUserEntity.Constraints.CityMaxLength)
            .WithMessage($"Grad može imati najviše {MarketUserEntity.Constraints.CityMaxLength} znakova.");

        RuleFor(x => x.Role)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Uloga je obavezna.")
            .IsInEnum().WithMessage("Uloga nije ispravna.");
    }
}
