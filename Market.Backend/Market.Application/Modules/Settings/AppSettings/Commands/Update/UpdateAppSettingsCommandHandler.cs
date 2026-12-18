namespace Market.Application.Modules.Settings.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateAppSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAppSettingsCommand request, CancellationToken ct)
    {
        // Bez AsNoTracking: red mijenjamo, pa EF mora pratiti izmjene za SaveChanges.
        var appSettings = await ctx.AppSettings.FirstOrDefaultAsync(ct);

        if (appSettings is null)
            throw new MarketNotFoundException("Postavke aplikacije nisu podesene.");

        appSettings.ExpiryWarningDays = request.ExpiryWarningDays;
        appSettings.DefaultMinStockLevel = request.DefaultMinStockLevel;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
