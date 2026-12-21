using Market.Domain.Entities.Medicines;

namespace Market.Application.Modules.Stock.Commands.CreateBatch;

public sealed class CreateStockBatchCommandValidator : AbstractValidator<CreateStockBatchCommand>
{
    private const int MaxQuantity = 100_000;

    public CreateStockBatchCommandValidator(TimeProvider timeProvider)
    {
        // Da li lijek postoji i da li je serija duplikat treba bazu -> provjera je u handleru
        RuleFor(x => x.MedicineId)
            .GreaterThan(0)
            .WithMessage("Lijek je obavezan.");

        RuleFor(x => x.BatchNumber)
            .NotEmpty()
            .WithMessage("Broj serije je obavezan.")
            .MaximumLength(StockBatchEntity.Constraints.BatchNumberMaxLength)
            .WithMessage($"Broj serije može imati maksimalno {StockBatchEntity.Constraints.BatchNumberMaxLength} karaktera.");

        RuleFor(x => x.ExpiryDate)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Rok trajanja je obavezan.")
            .GreaterThan(_ => DateOnly.FromDateTime(timeProvider.GetLocalNow().Date))
            .WithMessage("Rok trajanja mora biti u budućnosti.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(1, MaxQuantity)
            .WithMessage($"Količina mora biti između 1 i {MaxQuantity}.");
    }
}
