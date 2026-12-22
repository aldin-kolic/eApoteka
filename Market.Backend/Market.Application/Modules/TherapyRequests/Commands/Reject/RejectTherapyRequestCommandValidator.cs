using Market.Domain.Entities.Therapies;

namespace Market.Application.Modules.TherapyRequests.Commands.Reject;

public sealed class RejectTherapyRequestCommandValidator : AbstractValidator<RejectTherapyRequestCommand>
{
    public RejectTherapyRequestCommandValidator()
    {
        // razlog: obavezan + maksimalna duzina (konstanta iz entiteta), svako pravilo sa svojom porukom
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Razlog odbijanja je obavezan.")
            .MaximumLength(TherapyRequestEntity.Constraints.DoctorCommentMaxLength)
            .WithMessage($"Razlog može imati maksimalno {TherapyRequestEntity.Constraints.DoctorCommentMaxLength} karaktera.");
    }
}
