namespace Market.Application.Modules.Settings.AppSettings.Queries.Get;

public sealed class GetAppSettingsQueryHandler(IAppDbContext ctx) : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
{
    public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken cancellationToken)
    {
        var appSettings = await ctx.AppSettings
            .AsNoTracking()
            .Select(x => new GetAppSettingsQueryDto
            {
                ExpiryWarningDays = x.ExpiryWarningDays,
                DefaultMinStockLevel = x.DefaultMinStockLevel
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (appSettings == null)
            throw new MarketNotFoundException("Postavke aplikacije nisu podesene.");

        return appSettings;
    }
}
