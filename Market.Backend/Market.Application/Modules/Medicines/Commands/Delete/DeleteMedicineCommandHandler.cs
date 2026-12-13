namespace Market.Application.Modules.Medicines.Commands.Delete;

public sealed class DeleteMedicineCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteMedicineCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMedicineCommand request, CancellationToken ct)
    {
        var medicine = await ctx.Medicines
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (medicine is null)
            throw new MarketNotFoundException($"Lijek (ID={request.Id}) nije pronađen.");

        // Soft delete: Lijek ostaje u bazi, samo se postavi IsDeleted = true.
        ctx.Medicines.Remove(medicine);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
