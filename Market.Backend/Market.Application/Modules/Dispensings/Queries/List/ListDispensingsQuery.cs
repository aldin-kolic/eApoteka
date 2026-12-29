namespace Market.Application.Modules.Dispensings.Queries.List;

/// <summary>Izdavanja, najnovije prvo.</summary>
public sealed class ListDispensingsQuery : BasePagedQuery<ListDispensingsQueryDto>
{
    /// <summary>Samo izdavanja ovog pacijenta; null = sva.</summary>
    public int? PatientId { get; init; }
}
