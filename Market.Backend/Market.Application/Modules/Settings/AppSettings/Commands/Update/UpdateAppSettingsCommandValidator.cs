namespace Market.Application.Modules.Settings.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommandValidator : AbstractValidator<UpdateAppSettingsCommand>
{
    public UpdateAppSettingsCommandValidator()
    {
        RuleFor(x => x.ExpiryWarningDays)
            .InclusiveBetween(1, 365)
            .WithMessage("Broj dana za upozorenje prije isteka roka mora biti između 1 i 365.");

        RuleFor(x => x.DefaultMinStockLevel)
            .InclusiveBetween(0, 10000)
            .WithMessage("Podrazumijevana minimalna zaliha mora biti između 0 i 10000.");
    }
}
