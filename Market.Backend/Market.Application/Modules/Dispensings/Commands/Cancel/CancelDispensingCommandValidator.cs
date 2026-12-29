using Market.Domain.Entities.Dispensings;

namespace Market.Application.Modules.Dispensings.Commands.Cancel;

public sealed class CancelDispensingCommandValidator : AbstractValidator<CancelDispensingCommand>
{
    public CancelDispensingCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Razlog storna je obavezan.")
            .MaximumLength(DispensingEntity.Constraints.CancellationReasonMaxLength)
            .WithMessage($"Razlog može imati maksimalno {DispensingEntity.Constraints.CancellationReasonMaxLength} karaktera.");
    }
}
