namespace Market.Application.Modules.Dispensings.Commands.Cancel;

/// <summary>Storno cijelog izdavanja. Iznos povrata se ne šalje: uvijek je jednak uplati.</summary>
public sealed class CancelDispensingCommand : IRequest<Unit>
{
    // Id dolazi iz rute (postavlja ga kontroler), a Reason iz tijela zahtjeva
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
}
