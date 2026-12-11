namespace Market.Application.Modules.Medicines.Commands.Delete;

public sealed class DeleteMedicineCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteMedicineCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMedicineCommand request, CancellationToken ct)
    {
        var medicine = await ctx.Medicines
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (medicine is null)
            throw new MarketNotFoundException($"Lijek (ID={request.Id}) nije pronađen.");

        // Soft delete: from now on the previous rate of the currency is used again for this period.
        ctx.Medicines.Remove(medicine);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
