namespace Market.Application.Modules.Therapies.Queries.GetPdf;

public sealed class GetTherapyPdfQuery : IRequest<byte[]>
{
    public required int Id { get; init; }
}
