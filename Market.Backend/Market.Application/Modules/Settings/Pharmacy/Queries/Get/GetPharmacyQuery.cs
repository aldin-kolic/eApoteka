namespace Market.Application.Modules.Settings.Pharmacy.Queries.Get;

/// <summary>
/// Reads the pharmacy's details. There is only one pharmacy, so the query has no Id.
/// </summary>
public sealed class GetPharmacyQuery : IRequest<GetPharmacyQueryDto>
{
}
