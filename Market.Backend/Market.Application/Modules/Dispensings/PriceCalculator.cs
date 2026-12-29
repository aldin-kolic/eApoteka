namespace Market.Application.Modules.Dispensings;

/// <summary>Puna cijena i iznos koji plaća pacijent, u KM.</summary>
public sealed record PriceResult(decimal FullPrice, decimal PatientPays);

/// <summary>
/// Obračun cijene. O cijeni odlučuje lijek, a ne terapija: doktor može propisati i lijek van liste,
/// a tada pacijent plaća punu cijenu iako ima terapiju.
/// </summary>
public static class PriceCalculator
{
    /// <param name="isOnList">Lijek s liste: pacijent plaća participaciju. Van liste: punu cijenu.</param>
    /// <param name="price">Puna cijena jedne kutije.</param>
    /// <param name="participation">Participacija po kutiji; null samo za lijek van liste.</param>
    /// <param name="quantity">Broj kutija.</param>
    public static PriceResult Calculate(bool isOnList, decimal price, decimal? participation, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        // Bez izuzetka bi se lijek s liste bez participacije izdao besplatno, a da to niko ne primijeti
        if (isOnList && participation is null)
            throw new ArgumentException("Lijek s liste mora imati participaciju.", nameof(participation));

        var patientPaysPerBox = isOnList ? participation!.Value : price;

        return new PriceResult(price * quantity, patientPaysPerBox * quantity);
    }
}
