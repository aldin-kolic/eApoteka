using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Commands.Create;

public sealed class CreateTherapyRequestCommandValidator : AbstractValidator<CreateTherapyRequestCommand>
{
    public CreateTherapyRequestCommandValidator()
    {
        RuleFor(x => x.MedicineId)
            .GreaterThan(0)
            .WithMessage("Lijek je obavezan.");

        RuleFor(x => x.Note)
            .NotEmpty()
            .WithMessage("Poruka je obavezna.")
            .MaximumLength(TherapyRequestEntity.Constraints.NoteMaxLength)
            .WithMessage($"Poruka može imati maksimalno {TherapyRequestEntity.Constraints.NoteMaxLength} karaktera.");
    }
}
