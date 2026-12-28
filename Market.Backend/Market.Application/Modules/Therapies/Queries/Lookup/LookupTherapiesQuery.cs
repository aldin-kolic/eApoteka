namespace Market.Application.Modules.Therapies.Queries.Lookup;

public sealed class LookupTherapiesQuery : IRequest<LookupTherapiesQueryDto>
{
    /// <summary>JMBG pacijenta (ručni unos ili barkod) ili QR kod terapije.</summary>
    public string Code { get; init; } = string.Empty;
}
